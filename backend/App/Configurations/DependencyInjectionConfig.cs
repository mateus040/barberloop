using Cadeira.App.Security;
using Cadeira.Business.Interfaces.Services;
using Cadeira.Business.Services;
using Cadeira.Business.Services.Appointments;
using Cadeira.Business.Validations.ViewModels.Appointments;
using Cadeira.Business.Validations.ViewModels.Auth;
using Cadeira.Business.Validations.ViewModels.Catalog;
using Cadeira.Business.Validations.ViewModels.Schedule;
using Cadeira.Business.Validations.ViewModels.Shops;
using Cadeira.Business.Validations.ViewModels.Subscriptions;
using Cadeira.Business.Validations.ViewModels.Team;
using Cadeira.Business.ViewModels.Appointments;
using Cadeira.Business.ViewModels.Auth;
using Cadeira.Business.ViewModels.Catalog;
using Cadeira.Business.ViewModels.Schedule;
using Cadeira.Business.ViewModels.Shops;
using Cadeira.Business.ViewModels.Subscriptions;
using Cadeira.Business.ViewModels.Team;
using Cadeira.Data;
using Cadeira.Data.Interfaces;
using Cadeira.Data.Repository;
using Cadeira.Domain;
using FluentValidation;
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
        services.AddScoped<IPanelShopService, PanelShopService>();
        services.AddScoped<ITeamService, TeamService>();
        services.AddScoped<ICatalogService, CatalogService>();
        services.AddScoped<IScheduleService, ScheduleService>();
        services.AddScoped<IPublicShopService, PublicShopService>();
        services.AddScoped<AppointmentBooking>();
        services.AddScoped<IPublicAppointmentService, PublicAppointmentService>();
        services.AddScoped<IPanelAppointmentService, PanelAppointmentService>();
        services.AddScoped<ISubscriptionService, SubscriptionService>();

        services.AddScoped<IValidator<RegisterViewModel>, RegisterViewModelValidator>();
        services.AddScoped<IValidator<LoginViewModel>, LoginViewModelValidator>();
        services.AddScoped<IValidator<UpdateShopViewModel>, UpdateShopViewModelValidator>();
        services.AddScoped<IValidator<CreateBarberViewModel>, CreateBarberViewModelValidator>();
        services.AddScoped<IValidator<UpdateBarberViewModel>, UpdateBarberViewModelValidator>();
        services.AddScoped<IValidator<CreateMemberViewModel>, CreateMemberViewModelValidator>();
        services.AddScoped<IValidator<SaveServiceViewModel>, SaveServiceViewModelValidator>();
        services.AddScoped<IValidator<SetScheduleViewModel>, SetScheduleViewModelValidator>();
        services.AddScoped<IValidator<CreateBlockViewModel>, CreateBlockViewModelValidator>();
        services.AddScoped<IValidator<CreateBookingViewModel>, CreateBookingViewModelValidator>();
        services.AddScoped<IValidator<ChangeAppointmentStatusViewModel>, ChangeAppointmentStatusViewModelValidator>();
        services.AddScoped<IValidator<AppointmentRangeViewModel>, AppointmentRangeViewModelValidator>();
        services.AddScoped<IValidator<SimulatePlanViewModel>, SimulatePlanViewModelValidator>();
    }
}
