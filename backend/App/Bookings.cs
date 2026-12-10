using System.Text.Json;
using Cadeira.Business;
using Cadeira.Data;
using Cadeira.Domain;
using Microsoft.EntityFrameworkCore;

static class Bookings
{
    public static async Task<Calendar> Calendar(ShopDb db, Guid shop, DateTime from, DateTime to, CancellationToken ct)
        => new(await db.ForShop<Shift>(shop).ToListAsync(ct),
            await db.ForShop<Block>(shop).Where(x => x.StartUtc < to && x.EndUtc > from).ToListAsync(ct),
            await db.ForShop<Appointment>(shop).Where(x => x.StartUtc < to && x.EndUtc > from).ToListAsync(ct));

    public static IQueryable<Guid> Eligible(ShopDb db, Guid shop, Guid service, Guid? barber) =>
        from q in db.ForShop<Qualification>(shop)
        join b in db.ForShop<Barber>(shop) on q.BarberId equals b.Id
        where q.ServiceId == service && b.Active && (barber == null || b.Id == barber)
        select b.Id;

    public static object View(Appointment a, bool privateData = false) => new
    {
        a.Id, a.BarberId, a.ServiceId, a.ServiceName, a.CustomerName, a.Price, a.Status, a.PresenceConfirmed,
        Start = DateTime.SpecifyKind(a.StartUtc, DateTimeKind.Utc),
        End = DateTime.SpecifyKind(a.EndUtc.AddMinutes(-a.BufferMinutes), DateTimeKind.Utc),
        Contact = privateData ? a.Contact : null
    };

    public static void Event(ShopDb db, Appointment a, string action, string actor, string? detail = null) =>
        db.Add(new AppointmentEvent { ShopId = a.ShopId, AppointmentId = a.Id, Action = action, Actor = actor, Detail = detail, AtUtc = DateTime.UtcNow });

    public static async Task<Appointment> Find(ShopDb db, Guid shop, Guid id, CancellationToken ct) =>
        await db.ForShop<Appointment>(shop).SingleOrDefaultAsync(a => a.Id == id, ct) ?? throw Guard.Missing();

    public static async Task<Appointment> Create(ShopDb db, Guid shopId, Booking input, string token, string key, string actor, bool online, CancellationToken ct)
    {
        var customer = Guard.Required(input.CustomerName, 100);
        var contact = Guard.Required(input.Contact, 254);
        var fingerprint = Guard.Hash(JsonSerializer.Serialize(new { input, token, online }));
        await using var tx = await db.LockShop(shopId, ct);
        var existing = await db.ForShop<Appointment>(shopId).SingleOrDefaultAsync(x => x.RequestKey == key, ct);
        if (existing is not null)
        {
            if (existing.RequestHash != fingerprint) throw Guard.Conflict("Esta chave já foi usada em outro pedido.");
            return existing;
        }
        var shop = await db.Shops.SingleAsync(s => s.Id == shopId, ct);
        if (!Rules.CanBook(shop, await Guard.Subscription(db, shopId, ct), DateTime.UtcNow) ||
            (online && (!shop.Published || shop.Paused))) throw Guard.Conflict("A barbearia pausou novas reservas.");
        var service = await db.ForShop<Service>(shopId).SingleOrDefaultAsync(s => s.Id == input.ServiceId && (!online || s.Public), ct) ?? throw Guard.Missing();
        var start = input.Start.UtcDateTime;
        CheckDate(start);
        var minutes = service.Minutes + service.BufferMinutes;
        var end = start.AddMinutes(minutes);
        var calendar = await Calendar(db, shopId, start, end, ct);
        var barbers = await Eligible(db, shopId, service.Id, input.BarberId).ToListAsync(ct);
        var assigned = barbers.Order().FirstOrDefault(id => Rules.Fits(shop, calendar, id, start, minutes, DateTime.UtcNow, online));
        if (assigned == Guid.Empty) throw Guard.Conflict("O horário não está disponível. Escolha outro.");
        var a = new Appointment
        {
            ShopId = shopId, BarberId = assigned, ServiceId = service.Id, CustomerName = customer, Contact = contact,
            ServiceName = service.Name, Price = service.Price, Minutes = service.Minutes, BufferMinutes = service.BufferMinutes,
            StartUtc = start, EndUtc = end, ManageTokenHash = Guard.Hash(token), RequestKey = key, RequestHash = fingerprint
        };
        db.Add(a);
        Event(db, a, "Booked", actor);
        await db.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);
        return a;
    }

    public static void CheckDate(DateTime start)
    {
        if (start < DateTime.UtcNow.AddDays(-1) || start > DateTime.UtcNow.AddYears(1))
            throw new RuleException("invalid_date", "Selecione uma data dentro do próximo ano.");
    }

    public static async Task Move(ShopDb db, Appointment a, Move input, string actor, bool online, CancellationToken ct)
    {
        var now = DateTime.UtcNow;
        if (a.Status != AppointmentStatus.Scheduled || a.StartUtc <= now || (online && a.StartUtc < now.AddHours(2)))
            throw Guard.Conflict("Este atendimento não pode mais ser remarcado pelo link.");
        var shop = await db.Shops.SingleAsync(s => s.Id == a.ShopId, ct);
        if (!Rules.CanBook(shop, await Guard.Subscription(db, a.ShopId, ct), now) || (online && (!shop.Published || shop.Paused)))
            throw Guard.Conflict("A barbearia pausou novas reservas. Entre em contato com a equipe.");
        if (!await Eligible(db, a.ShopId, a.ServiceId, input.BarberId).AnyAsync(ct)) throw Guard.Missing();
        var start = input.Start.UtcDateTime;
        CheckDate(start);
        var end = start.AddMinutes(a.Minutes + a.BufferMinutes);
        var calendar = await Calendar(db, a.ShopId, start, end, ct);
        if (!Rules.Fits(shop, calendar, input.BarberId, start, a.Minutes + a.BufferMinutes, now, online, a.Id))
            throw Guard.Conflict("O novo horário não está disponível. A reserva anterior foi mantida.");
        Event(db, a, "Rescheduled", actor, $"{a.StartUtc:O} ({a.BarberId}) → {start:O} ({input.BarberId})");
        a.StartUtc = start;
        a.EndUtc = end;
        a.BarberId = input.BarberId;
        a.PresenceConfirmed = false;
    }
}
