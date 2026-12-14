using Cadeira.Business.Exceptions;
using Cadeira.Business.Interfaces.Services;
using Cadeira.Business.Resources;
using Cadeira.Business.Rules;
using Cadeira.Business.Security;
using Cadeira.Business.Validations;
using Cadeira.Business.ViewModels.Shops;
using Cadeira.Data.Interfaces;
using Cadeira.Domain;
using FluentValidation;

namespace Cadeira.Business.Services;

public sealed class PanelShopService(
    StaffAccess access,
    IShopRepository shops,
    ICatalogRepository catalog,
    IAgendaRepository agenda,
    IValidator<UpdateShopViewModel> validator) : IPanelShopService
{
    public async Task<PanelShopViewModel> GetAsync(StaffIdentity staff, CancellationToken ct)
    {
        var member = await access.GetAsync(staff, ct);
        var shop = await shops.GetAsync(member.ShopId, ct);

        return new(ShopViewModel.From(shop), member.Role, member.BarberId);
    }

    public Task<ShopViewModel> UpdateAsync(StaffIdentity staff, UpdateShopViewModel input, CancellationToken ct) =>
        access.WriteAsync(staff, async member =>
        {
            StaffAccess.RequireOwner(member);

            var shop = await shops.GetAsync(member.ShopId, ct);
            if (input.Published && !shop.Published)
                await EnsureCanPublishAsync(shop, ct);

            validator.ValidateInput(input);
            shop.Name = input.Name.Trim();
            shop.Address = input.Address.Trim();
            shop.Published = input.Published;
            shop.Paused = input.Paused;

            return ShopViewModel.From(shop);
        }, ct);

    private async Task EnsureCanPublishAsync(Shop shop, CancellationToken ct)
    {
        var zone = TimeZoneInfo.FindSystemTimeZoneById(shop.TimeZone);
        var now = DateTime.UtcNow;
        var date = DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(now, zone));
        var calendar = await agenda.ReadCalendarAsync(shop.Id, now, now.AddDays(31), ct);
        var publicServices = await catalog.ListServicesAsync(shop.Id, true, ct);

        foreach (var service in publicServices)
        {
            var barbers = await catalog.ListEligibleBarbersAsync(shop.Id, service.Id, null, ct);
            var minutes = service.Minutes + service.BufferMinutes;
            if (barbers.Count != 0 && Enumerable.Range(0, 30).Any(i =>
                AgendaRules.Slots(shop, calendar, barbers, date.AddDays(i), minutes, now).Count > 0))
                return;
        }

        throw RuleException.Conflict(ApiMessages.PublishRequiresAvailability);
    }
}
