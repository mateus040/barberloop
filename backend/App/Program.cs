using Cadeira.App.Configurations;
using Cadeira.App.Middleware;
using Cadeira.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddCadeiraApi(builder.Environment);
builder.Services.AddCadeiraDependencies(builder.Configuration);

var app = builder.Build();
if (args.Contains("--init-db"))
{
    using var scope = app.Services.CreateScope();
    await scope.ServiceProvider.GetRequiredService<ShopDb>().Database.MigrateAsync();
    return;
}

app.UseMiddleware<ApiResponseMiddleware>();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapGet("/health", () => Results.Ok(new { status = "ok" }));
app.Run();
