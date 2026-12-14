using Cadeira.App.Security;
using Cadeira.Business.Interfaces.Services;
using Cadeira.Business.Services;
using Cadeira.Data;
using Cadeira.Data.Interfaces;
using Cadeira.Data.Repository;
using Cadeira.Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Cadeira.App.Configurations;

internal static class DependencyInjectionConfig
{
    public static void AddCadeiraDependencies(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<ShopDb>(options => options.UseSqlServer(configuration.GetConnectionString("Cadeira")));
        services.AddScoped<IShopRepository, ShopRepository>();
        services.AddScoped<ICatalogRepository, CatalogRepository>();
        services.AddScoped<IAgendaRepository, AgendaRepository>();
        services.AddScoped<IShopUnitOfWork, ShopUnitOfWork>();

        services.AddScoped<IPasswordHasher<Member>, PasswordHasher<Member>>();
        services.AddScoped<IMemberPassword, MemberPassword>();
        services.AddScoped<StaffAccess>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<ICatalogService, CatalogService>();
        services.AddScoped<IPublicShopService, PublicShopService>();
        services.AddScoped<IAppointmentService, AppointmentService>();
        services.AddScoped<ISubscriptionService, SubscriptionService>();
    }
}
