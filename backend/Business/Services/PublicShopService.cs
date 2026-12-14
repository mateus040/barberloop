using Cadeira.Business.Interfaces.Services;
using Cadeira.Business.Validations;
using Cadeira.Business.ViewModels;
using Cadeira.Data.Interfaces;
using Cadeira.Domain;

namespace Cadeira.Business.Services;

public sealed class PublicShopService(IShopRepository shops, ICatalogRepository catalog, IAgendaRepository agenda) : IPublicShopService
{
    public async Task<PublicShop> GetAsync(string slug, CancellationToken ct)
    {
        var shop = await shops.FindBySlugAsync(slug, true, ct) ?? throw Guard.Missing();
        var services = await catalog.ListServicesAsync(shop.Id, true, ct);
        var barbers = await catalog.ListBarbersAsync(shop.Id, true, ct);
        var acceptingBookings = !shop.Paused && Rules.CanBook(shop, await shops.FindSubscriptionAsync(shop.Id, ct), DateTime.UtcNow);
        return new(shop.Name, shop.Slug, shop.Address, shop.TimeZone,
            services.Select(x => new PublicService(x.Id, x.Name, x.Price, x.Minutes)).ToArray(),
            barbers.Select(x => new PublicBarber(x.Id, x.Name)).ToArray(), acceptingBookings);
    }

    public async Task<IReadOnlyList<Slot>> CheckAvailabilityAsync(string slug, Guid serviceId, DateOnly date, Guid? barberId, CancellationToken ct)
    {
        var shop = await shops.FindBySlugAsync(slug, true, ct) ?? throw Guard.Missing();
        var now = DateTime.UtcNow;
        var zone = TimeZoneInfo.FindSystemTimeZoneById(shop.TimeZone);
        var today = DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(now, zone));
        if (date < today || date >= today.AddDays(30) || shop.Paused || !Rules.CanBook(shop, await shops.FindSubscriptionAsync(shop.Id, ct), now))
            return [];

        var service = await catalog.FindServiceAsync(shop.Id, serviceId, true, ct) ?? throw Guard.Missing();
        var barbers = await catalog.ListEligibleBarbersAsync(shop.Id, serviceId, barberId, ct);
        var midnight = date.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var calendar = await agenda.ReadCalendarAsync(shop.Id, midnight.AddDays(-1), midnight.AddDays(2), ct);
        return Rules.Slots(shop, calendar, barbers, date, service.Minutes + service.BufferMinutes, now);
    }
}
