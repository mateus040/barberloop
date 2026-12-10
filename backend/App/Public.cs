using System.Security.Cryptography;
using Cadeira.Business;
using Cadeira.Data;
using Cadeira.Domain;
using Microsoft.EntityFrameworkCore;

static class Public
{
    public static async Task<IResult> Profile(string slug, ShopDb db, CancellationToken ct)
    {
        var s = await Guard.ShopBySlug(db, slug, true, ct);
        var services = await db.ForShop<Service>(s.Id).Where(x => x.Public)
            .Select(x => new { x.Id, x.Name, x.Price, x.Minutes }).ToListAsync(ct);
        var barbers = await db.ForShop<Barber>(s.Id).Where(x => x.Active)
            .Select(x => new { x.Id, x.Name }).ToListAsync(ct);
        return Results.Ok(new { s.Name, s.Slug, s.Address, s.TimeZone, services, barbers,
            acceptingBookings = !s.Paused && Rules.CanBook(s, await Guard.Subscription(db, s.Id, ct), DateTime.UtcNow) });
    }

    public static async Task<IResult> Availability(string slug, Guid serviceId, DateOnly date, Guid? barberId, ShopDb db, CancellationToken ct)
    {
        var s = await Guard.ShopBySlug(db, slug, true, ct);
        var now = DateTime.UtcNow;
        var zone = TimeZoneInfo.FindSystemTimeZoneById(s.TimeZone);
        var today = DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(now, zone));
        if (date < today || date >= today.AddDays(30) || s.Paused || !Rules.CanBook(s, await Guard.Subscription(db, s.Id, ct), now))
            return Results.Ok(Array.Empty<Slot>());
        var service = await db.ForShop<Service>(s.Id).SingleOrDefaultAsync(x => x.Id == serviceId && x.Public, ct) ?? throw Guard.Missing();
        var barbers = await Bookings.Eligible(db, s.Id, serviceId, barberId).ToListAsync(ct);
        var midnight = date.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var calendar = await Bookings.Calendar(db, s.Id, midnight.AddDays(-1), midnight.AddDays(2), ct);
        return Results.Ok(Rules.Slots(s, calendar, barbers, date, service.Minutes + service.BufferMinutes, now));
    }

    public static string Token(HttpRequest request)
    {
        var token = request.Headers["X-Booking-Token"].ToString();
        if (token.Length != 64 || !token.All(Uri.IsHexDigit)) throw Guard.Missing();
        return token;
    }

    public static string Key(HttpRequest request) => Guard.Required(request.Headers["Idempotency-Key"].ToString(), 80);

    public static async Task<IResult> Book(string slug, Booking input, HttpContext ctx, ShopDb db, CancellationToken ct)
    {
        var s = await Guard.ShopBySlug(db, slug, true, ct);
        var a = await Bookings.Create(db, s.Id, input, Token(ctx.Request), Key(ctx.Request), "public", true, ct);
        return Results.Created($"/api/public/shops/{slug}/appointments/{a.Id}", Bookings.View(a));
    }

    private static async Task<Appointment> Owned(ShopDb db, Guid shop, Guid id, HttpContext ctx, CancellationToken ct)
    {
        ctx.Response.Headers.CacheControl = "no-store";
        var token = Token(ctx.Request);
        var a = await Bookings.Find(db, shop, id, ct);
        if (!CryptographicOperations.FixedTimeEquals(Convert.FromHexString(a.ManageTokenHash), Convert.FromHexString(Guard.Hash(token))) ||
            a.StartUtc < DateTime.UtcNow.AddDays(-1)) throw Guard.Missing();
        return a;
    }

    public static async Task<IResult> Get(string slug, Guid id, HttpContext ctx, ShopDb db, CancellationToken ct)
    {
        var s = await Guard.ShopBySlug(db, slug, false, ct);
        return Results.Ok(Bookings.View(await Owned(db, s.Id, id, ctx, ct)));
    }

    public static Task<IResult> Cancel(string slug, Guid id, HttpContext ctx, ShopDb db, CancellationToken ct) =>
        Change(slug, id, ctx, db, (a, _) =>
        {
            if (a.StartUtc < DateTime.UtcNow.AddHours(2)) throw Guard.Conflict("Faltam menos de 2 horas. Fale com a barbearia.");
            if (a.Status != AppointmentStatus.Cancelled)
            {
                Rules.Transition(a, AppointmentStatus.Cancelled, DateTime.UtcNow);
                Bookings.Event(db, a, "Cancelled", "public");
            }
            return Task.CompletedTask;
        }, ct);

    public static Task<IResult> Confirm(string slug, Guid id, HttpContext ctx, ShopDb db, CancellationToken ct) =>
        Change(slug, id, ctx, db, (a, _) =>
        {
            if (a.Status != AppointmentStatus.Scheduled || a.StartUtc <= DateTime.UtcNow) throw Guard.Conflict("Esta reserva não aceita confirmação.");
            if (!a.PresenceConfirmed)
            {
                a.PresenceConfirmed = true;
                Bookings.Event(db, a, "PresenceConfirmed", "public");
            }
            return Task.CompletedTask;
        }, ct);

    public static Task<IResult> Reschedule(string slug, Guid id, Move input, HttpContext ctx, ShopDb db, CancellationToken ct) =>
        Change(slug, id, ctx, db, (a, token) => Bookings.Move(db, a, input, "public", true, token), ct);

    private static async Task<IResult> Change(string slug, Guid id, HttpContext ctx, ShopDb db, Func<Appointment, CancellationToken, Task> change, CancellationToken ct)
    {
        var s = await Guard.ShopBySlug(db, slug, false, ct);
        await using var tx = await db.LockShop(s.Id, ct);
        var appointment = await Owned(db, s.Id, id, ctx, ct);
        await change(appointment, ct);
        await db.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);
        return Results.Ok(Bookings.View(appointment));
    }
}
