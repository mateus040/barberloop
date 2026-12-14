using Cadeira.Business.Exceptions;
using Cadeira.Business.Interfaces.Services;
using Cadeira.Business.Rules;
using Cadeira.Business.ViewModels.Schedule;
using Cadeira.Business.ViewModels.Shops;
using Cadeira.Data.Interfaces;

namespace Cadeira.Business.Services;

public sealed class PublicShopService(
    IShopRepository shops,
    ICatalogRepository catalog,
    IAgendaRepository agenda) : IPublicShopService
{
    public async Task<PublicShopViewModel> GetAsync(string slug, CancellationToken ct)
    {
        var shop = await shops.FindBySlugAsync(slug, true, ct) ?? throw RuleException.NotFound();
        var services = await catalog.ListServicesAsync(shop.Id, true, ct);
        var barbers = await catalog.ListBarbersAsync(shop.Id, true, ct);
        var subscription = await shops.FindSubscriptionAsync(shop.Id, ct);
        var acceptingBookings = !shop.Paused && AgendaRules.CanBook(shop, subscription, DateTime.UtcNow);

        return new(shop.Name, shop.Slug, shop.Address, shop.TimeZone,
            services.Select(x => new PublicServiceViewModel(x.Id, x.Name, x.Price, x.Minutes)).ToArray(),
            barbers.Select(x => new PublicBarberViewModel(x.Id, x.Name)).ToArray(), acceptingBookings);
    }

    public async Task<IReadOnlyList<SlotViewModel>> CheckAvailabilityAsync(
        string slug, Guid serviceId, DateOnly date, Guid? barberId, CancellationToken ct)
    {
        var shop = await shops.FindBySlugAsync(slug, true, ct) ?? throw RuleException.NotFound();
        var now = DateTime.UtcNow;
        var zone = TimeZoneInfo.FindSystemTimeZoneById(shop.TimeZone);
        var today = DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(now, zone));
        if (date < today || date >= today.AddDays(30) || shop.Paused ||
            !AgendaRules.CanBook(shop, await shops.FindSubscriptionAsync(shop.Id, ct), now))
            return [];

        var service = await catalog.FindServiceAsync(shop.Id, serviceId, true, ct) ?? throw RuleException.NotFound();
        var barbers = await catalog.ListEligibleBarbersAsync(shop.Id, serviceId, barberId, ct);
        var midnight = date.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var calendar = await agenda.ReadCalendarAsync(shop.Id, midnight.AddDays(-1), midnight.AddDays(2), ct);
        return AgendaRules.Slots(shop, calendar, barbers, date, service.Minutes + service.BufferMinutes, now);
    }
}
