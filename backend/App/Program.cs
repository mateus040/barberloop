using System.Security.Claims;
using System.Text.Json.Serialization;
using Cadeira.Business;
using Cadeira.Data;
using Cadeira.Domain;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<ShopDb>(o => o.UseSqlServer(builder.Configuration.GetConnectionString("Cadeira")));
builder.Services.AddScoped<IPasswordHasher<Member>, PasswordHasher<Member>>();
builder.Services.ConfigureHttpJsonOptions(o => o.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddAuthentication("team").AddCookie("team", o =>
{
    o.Cookie.Name = "cadeira.team";
    o.Cookie.HttpOnly = true;
    o.Cookie.SameSite = SameSiteMode.Strict;
    o.Cookie.SecurePolicy = builder.Environment.IsDevelopment() ? CookieSecurePolicy.SameAsRequest : CookieSecurePolicy.Always;
    o.ExpireTimeSpan = TimeSpan.FromHours(8);
    o.Events.OnRedirectToLogin = ctx => { ctx.Response.StatusCode = 401; return Task.CompletedTask; };
    o.Events.OnRedirectToAccessDenied = ctx => { ctx.Response.StatusCode = 403; return Task.CompletedTask; };
});
builder.Services.AddAuthorization();
builder.Services.AddRateLimiter(o =>
{
    o.RejectionStatusCode = 429;
    o.AddPolicy("public", c => System.Threading.RateLimiting.RateLimitPartition.GetFixedWindowLimiter(
        c.Connection.RemoteIpAddress?.ToString() ?? "local",
        _ => new() { PermitLimit = 60, Window = TimeSpan.FromMinutes(1) }));
});

var app = builder.Build();
app.Use(async (ctx, next) =>
{
    if (ctx.Request.Path.StartsWithSegments("/api/panel") || ctx.Request.Path.StartsWithSegments("/api/auth"))
        ctx.Response.Headers.CacheControl = "no-store";
    try { await next(); }
    catch (RuleException e) { await Results.Problem(statusCode: e.Status, title: e.Message, extensions: new Dictionary<string, object?> { ["code"] = e.Code }).ExecuteAsync(ctx); }
    catch (SqlException e) when (e.Number is 51001 or 1205) { await Results.Problem(statusCode: 409, title: "A agenda mudou. Atualize e tente novamente.").ExecuteAsync(ctx); }
    catch (DbUpdateException e) when (e.InnerException is SqlException { Number: 2601 or 2627 })
    { await Results.Problem(statusCode: 409, title: "Já existe um registro com estes dados.").ExecuteAsync(ctx); }
});
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

if (args.Contains("--init-db"))
{
    using var scope = app.Services.CreateScope();
    await scope.ServiceProvider.GetRequiredService<ShopDb>().Database.MigrateAsync();
    return;
}

var auth = app.MapGroup("/api/auth").RequireRateLimiting("public");
auth.MapPost("/register", async (Register input, ShopDb db, IPasswordHasher<Member> hasher, HttpContext ctx, CancellationToken ct) =>
{
    Guard.Slug(input.Slug);
    Guard.Credentials(input.Email, input.Password);
    var shop = new Shop { Name = Guard.Required(input.Name, 100), Slug = input.Slug, Address = Guard.Required(input.Address, 250), TrialEndsUtc = DateTime.UtcNow.AddDays(14) };
    var member = new Member { ShopId = shop.Id, Email = Guard.Email(input.Email), PasswordHash = "" };
    member.PasswordHash = hasher.HashPassword(member, input.Password);
    db.AddRange(shop, member);
    await db.SaveChangesAsync(ct);
    await SignIn(ctx, member);
    return Results.Created($"/api/public/shops/{shop.Slug}", new { shop.Id, shop.Slug, shop.TrialEndsUtc });
});
auth.MapPost("/login", async (Login input, ShopDb db, IPasswordHasher<Member> hasher, HttpContext ctx, CancellationToken ct) =>
{
    Guard.Slug(input.Slug);
    Guard.Credentials(input.Email, input.Password);
    var shop = await db.Shops.SingleOrDefaultAsync(s => s.Slug == input.Slug, ct);
    var member = shop is null ? null : await db.ForShop<Member>(shop.Id).SingleOrDefaultAsync(m => m.Email == Guard.Email(input.Email), ct);
    if (member is null || hasher.VerifyHashedPassword(member, member.PasswordHash, input.Password) == PasswordVerificationResult.Failed)
        return Results.Unauthorized();
    await SignIn(ctx, member);
    return Results.NoContent();
});
auth.MapPost("/logout", async (HttpContext ctx) => { await ctx.SignOutAsync("team"); return Results.NoContent(); }).RequireAuthorization();

var panel = app.MapGroup("/api/panel").RequireAuthorization();
panel.MapGet("/shop", Panel.GetShop);
panel.MapPut("/shop", Panel.UpdateShop);
panel.MapGet("/catalog", Panel.Catalog);
panel.MapPost("/barbers", Panel.AddBarber);
panel.MapPut("/barbers/{id:guid}", Panel.UpdateBarber);
panel.MapPost("/members", Panel.AddMember);
panel.MapDelete("/members/{id:guid}", Panel.RemoveMember);
panel.MapPost("/services", Panel.AddService);
panel.MapPut("/services/{id:guid}", Panel.UpdateService);
panel.MapPut("/barbers/{id:guid}/services", Panel.Qualify);
panel.MapPut("/schedule", Panel.SetSchedule);
panel.MapPost("/blocks", Panel.AddBlock);
panel.MapDelete("/blocks/{id:guid}", Panel.RemoveBlock);
panel.MapGet("/appointments", Panel.Agenda);
panel.MapGet("/appointments/export", Panel.Export);
panel.MapPost("/appointments", Panel.Book);
panel.MapPatch("/appointments/{id:guid}/status", Panel.ChangeStatus);
panel.MapPost("/appointments/{id:guid}/reschedule", Panel.Reschedule);
panel.MapGet("/subscription", Panel.GetPlan);
panel.MapPost("/subscription/cancel", Panel.CancelPlan);
if (app.Environment.IsDevelopment())
    panel.MapPost("/subscription/simulate", Panel.SimulatePlan);

var pub = app.MapGroup("/api/public/shops/{slug}").RequireRateLimiting("public");
pub.MapGet("", Public.Profile);
pub.MapGet("/availability", Public.Availability);
pub.MapPost("/appointments", Public.Book);
pub.MapGet("/appointments/{id:guid}", Public.Get);
pub.MapPost("/appointments/{id:guid}/cancel", Public.Cancel);
pub.MapPost("/appointments/{id:guid}/confirm", Public.Confirm);
pub.MapPost("/appointments/{id:guid}/reschedule", Public.Reschedule);
app.Run();

static Task SignIn(HttpContext ctx, Member member) => ctx.SignInAsync("team",
    new ClaimsPrincipal(new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier, member.Id.ToString()),
        new Claim("shop", member.ShopId.ToString())], "team")));
