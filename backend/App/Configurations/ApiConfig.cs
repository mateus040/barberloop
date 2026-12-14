using System.Text.Json.Serialization;
using System.Threading.RateLimiting;
using Cadeira.App.Security;
using Microsoft.AspNetCore.Mvc;

namespace Cadeira.App.Configurations;

internal static class ApiConfig
{
    public const string PublicRateLimit = "public";

    public static void AddCadeiraApi(this IServiceCollection services, IWebHostEnvironment environment)
    {
        services.AddControllers(options =>
        {
            options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
            if (!environment.IsDevelopment()) options.Conventions.Add(new DevelopmentRoutes());
        })
        .ConfigureApiBehaviorOptions(options =>
        {
            options.SuppressMapClientErrors = true;
            options.InvalidModelStateResponseFactory = _ => new BadRequestResult();
        })
        .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

        services.AddAuthentication(TeamSession.Scheme).AddCookie(TeamSession.Scheme, options =>
        {
            options.Cookie.Name = "cadeira.team";
            options.Cookie.HttpOnly = true;
            options.Cookie.SameSite = SameSiteMode.Strict;
            options.Cookie.SecurePolicy = environment.IsDevelopment()
                ? CookieSecurePolicy.SameAsRequest
                : CookieSecurePolicy.Always;
            options.ExpireTimeSpan = TimeSpan.FromHours(8);
            options.Events.OnRedirectToLogin = context =>
            {
                context.Response.StatusCode = 401;
                return Task.CompletedTask;
            };
            options.Events.OnRedirectToAccessDenied = context =>
            {
                context.Response.StatusCode = 403;
                return Task.CompletedTask;
            };
        });
        services.AddAuthorization();
        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = 429;
            options.AddPolicy(PublicRateLimit, context => RateLimitPartition.GetFixedWindowLimiter(
                context.Connection.RemoteIpAddress?.ToString() ?? "local",
                _ => new() { PermitLimit = 60, Window = TimeSpan.FromMinutes(1) }));
        });
    }
}
