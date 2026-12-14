using System.Security.Cryptography;
using System.Text.Json;
using Cadeira.Business.Interfaces.Services;
using Cadeira.Business.Validations;
using Cadeira.Business.ViewModels;
using Cadeira.Data.Interfaces;
using Cadeira.Domain;

namespace Cadeira.Business.Services;

public sealed class AppointmentService(StaffAccess access, IShopRepository shops, ICatalogRepository catalog,
    IAgendaRepository agenda, IShopUnitOfWork unitOfWork) : IAppointmentService
{
    public async Task<AppointmentView> BookOnlineAsync(string slug, Booking input, string token, string key, CancellationToken ct)
    {
        var shop = await shops.FindBySlugAsync(slug, true, ct) ?? throw Guard.Missing();
        return View(await CreateAsync(shop.Id, input, token, key, "public", true, ct));
    }

    public async Task<AppointmentView> GetOnlineAsync(string slug, Guid id, string token, CancellationToken ct)
    {
        var shop = await shops.FindBySlugAsync(slug, false, ct) ?? throw Guard.Missing();
        return View(await FindOwnedAsync(shop.Id, id, token, ct));
    }

    public Task<AppointmentView> CancelOnlineAsync(string slug, Guid id, string token, CancellationToken ct) =>
        ChangeOnlineAsync(slug, id, token, appointment =>
        {
            if (appointment.StartUtc < DateTime.UtcNow.AddHours(2))
                throw Guard.Conflict("Faltam menos de 2 horas. Fale com a barbearia.");
            if (appointment.Status != AppointmentStatus.Cancelled)
            {
                Rules.Transition(appointment, AppointmentStatus.Cancelled, DateTime.UtcNow);
                AddEvent(appointment, "Cancelled", "public");
            }
            return Task.CompletedTask;
        }, ct);

    public Task<AppointmentView> ConfirmOnlineAsync(string slug, Guid id, string token, CancellationToken ct) =>
        ChangeOnlineAsync(slug, id, token, appointment =>
        {
            if (appointment.Status != AppointmentStatus.Scheduled || appointment.StartUtc <= DateTime.UtcNow)
                throw Guard.Conflict("Esta reserva não aceita confirmação.");
            if (!appointment.PresenceConfirmed)
            {
                appointment.PresenceConfirmed = true;
                AddEvent(appointment, "PresenceConfirmed", "public");
            }
            return Task.CompletedTask;
        }, ct);

    public Task<AppointmentView> RescheduleOnlineAsync(string slug, Guid id, Move input, string token, CancellationToken ct) =>
        ChangeOnlineAsync(slug, id, token, appointment => MoveAsync(appointment, input, "public", true, ct), ct);

    private async Task<AppointmentView> ChangeOnlineAsync(string slug, Guid id, string token, Func<Appointment, Task> change, CancellationToken ct)
    {
        var shop = await shops.FindBySlugAsync(slug, false, ct) ?? throw Guard.Missing();
        return await unitOfWork.InTransactionAsync(shop.Id, async () =>
        {
            var appointment = await FindOwnedAsync(shop.Id, id, token, ct);
            await change(appointment);
            return View(appointment);
        }, ct);
    }

    private async Task<Appointment> FindOwnedAsync(Guid shopId, Guid id, string token, CancellationToken ct)
    {
        Guard.BookingToken(token);
        var appointment = await FindAsync(shopId, id, ct);
        if (!CryptographicOperations.FixedTimeEquals(Convert.FromHexString(appointment.ManageTokenHash), Convert.FromHexString(Guard.Hash(token))) ||
            appointment.StartUtc < DateTime.UtcNow.AddDays(-1)) throw Guard.Missing();
        return appointment;
    }

    public async Task<IReadOnlyList<AppointmentView>> ListAsync(StaffIdentity staff, DateTimeOffset from, DateTimeOffset to, CancellationToken ct)
    {
        var member = await access.GetAsync(staff, ct);
        return (await ReadRangeAsync(member, from, to, ct)).Select(x => View(x, true)).ToArray();
    }

    public async Task<IReadOnlyList<AppointmentExportRow>> ExportAsync(StaffIdentity staff, DateTimeOffset from, DateTimeOffset to, CancellationToken ct)
    {
        var member = await access.GetAsync(staff, ct);
        Guard.Owner(member);
        return (await ReadRangeAsync(member, from, to, ct))
            .Select(x => new AppointmentExportRow(x.StartUtc, x.CustomerName, x.Contact, x.ServiceName, x.Price, x.Status)).ToArray();
    }

    private Task<List<Appointment>> ReadRangeAsync(Member member, DateTimeOffset from, DateTimeOffset to, CancellationToken ct)
    {
        if (from >= to || to - from > TimeSpan.FromDays(93))
            throw new RuleException("invalid_range", "Selecione um intervalo de até 93 dias.");
        return agenda.ListAppointmentsAsync(member.ShopId, from.UtcDateTime, to.UtcDateTime, member.Role == "Barber", member.BarberId, ct);
    }

    public async Task<AppointmentView> BookAtDeskAsync(StaffIdentity staff, Booking input, string token, string key, CancellationToken ct)
    {
        var member = await access.GetAsync(staff, ct);
        Guard.Operations(member);
        return View(await CreateAsync(member.ShopId, input, token, key, member.Id.ToString(), false, ct), true);
    }

    public Task<AppointmentView> ChangeStatusAsync(StaffIdentity staff, Guid id, StatusInput input, CancellationToken ct) =>
        access.WriteAsync(staff, async member =>
        {
            var appointment = await FindAsync(member.ShopId, id, ct);
            Guard.Scope(member, appointment.BarberId);
            Rules.Transition(appointment, input.Status, DateTime.UtcNow);
            var reason = input.Status == AppointmentStatus.Cancelled ? Guard.Required(input.Reason, 200) : null;
            AddEvent(appointment, input.Status.ToString(), member.Id.ToString(), reason);
            return View(appointment, true);
        }, ct);

    public Task<AppointmentView> RescheduleAsync(StaffIdentity staff, Guid id, Move input, CancellationToken ct) =>
        access.WriteAsync(staff, async member =>
        {
            Guard.Operations(member);
            var appointment = await FindAsync(member.ShopId, id, ct);
            await MoveAsync(appointment, input, member.Id.ToString(), false, ct);
            return View(appointment, true);
        }, ct);

    private async Task<Appointment> FindAsync(Guid shopId, Guid id, CancellationToken ct) =>
        await agenda.FindAppointmentAsync(shopId, id, ct) ?? throw Guard.Missing();

    private Task<Appointment> CreateAsync(Guid shopId, Booking input, string token, string key, string actor, bool online, CancellationToken ct)
    {
        Guard.BookingToken(token);
        key = Guard.Required(key, 80);
        var customer = Guard.Required(input.CustomerName, 100);
        var contact = Guard.Required(input.Contact, 254);
        var fingerprint = Guard.Hash(JsonSerializer.Serialize(new { input, token, online }));
        return unitOfWork.InTransactionAsync(shopId, async () =>
        {
            var existing = await agenda.FindByRequestKeyAsync(shopId, key, ct);
            if (existing is not null)
            {
                if (existing.RequestHash != fingerprint) throw Guard.Conflict("Esta chave já foi usada em outro pedido.");
                return existing;
            }

            var shop = await shops.GetAsync(shopId, ct);
            if (!Rules.CanBook(shop, await shops.FindSubscriptionAsync(shopId, ct), DateTime.UtcNow) ||
                (online && (!shop.Published || shop.Paused))) throw Guard.Conflict("A barbearia pausou novas reservas.");
            var service = await catalog.FindServiceAsync(shopId, input.ServiceId, online, ct) ?? throw Guard.Missing();
            var start = input.Start.UtcDateTime;
            Guard.BookingDate(start);
            var minutes = service.Minutes + service.BufferMinutes;
            var end = start.AddMinutes(minutes);
            var calendar = await agenda.ReadCalendarAsync(shopId, start, end, ct);
            var barbers = await catalog.ListEligibleBarbersAsync(shopId, service.Id, input.BarberId, ct);
            var assigned = barbers.Order().FirstOrDefault(id => Rules.Fits(shop, calendar, id, start, minutes, DateTime.UtcNow, online));
            if (assigned == Guid.Empty) throw Guard.Conflict("O horário não está disponível. Escolha outro.");
            var appointment = new Appointment
            {
                ShopId = shopId, BarberId = assigned, ServiceId = service.Id, CustomerName = customer, Contact = contact,
                ServiceName = service.Name, Price = service.Price, Minutes = service.Minutes, BufferMinutes = service.BufferMinutes,
                StartUtc = start, EndUtc = end, ManageTokenHash = Guard.Hash(token), RequestKey = key, RequestHash = fingerprint
            };
            agenda.Add(appointment);
            AddEvent(appointment, "Booked", actor);
            return appointment;
        }, ct);
    }

    private async Task MoveAsync(Appointment appointment, Move input, string actor, bool online, CancellationToken ct)
    {
        var now = DateTime.UtcNow;
        if (appointment.Status != AppointmentStatus.Scheduled || appointment.StartUtc <= now || (online && appointment.StartUtc < now.AddHours(2)))
            throw Guard.Conflict("Este atendimento não pode mais ser remarcado pelo link.");
        var shop = await shops.GetAsync(appointment.ShopId, ct);
        if (!Rules.CanBook(shop, await shops.FindSubscriptionAsync(shop.Id, ct), now) || (online && (!shop.Published || shop.Paused)))
            throw Guard.Conflict("A barbearia pausou novas reservas. Entre em contato com a equipe.");
        if (!await catalog.IsEligibleAsync(shop.Id, appointment.ServiceId, input.BarberId, ct)) throw Guard.Missing();
        var start = input.Start.UtcDateTime;
        Guard.BookingDate(start);
        var minutes = appointment.Minutes + appointment.BufferMinutes;
        var end = start.AddMinutes(minutes);
        var calendar = await agenda.ReadCalendarAsync(shop.Id, start, end, ct);
        if (!Rules.Fits(shop, calendar, input.BarberId, start, minutes, now, online, appointment.Id))
            throw Guard.Conflict("O novo horário não está disponível. A reserva anterior foi mantida.");
        AddEvent(appointment, "Rescheduled", actor, $"{appointment.StartUtc:O} ({appointment.BarberId}) → {start:O} ({input.BarberId})");
        appointment.StartUtc = start;
        appointment.EndUtc = end;
        appointment.BarberId = input.BarberId;
        appointment.PresenceConfirmed = false;
    }

    private void AddEvent(Appointment appointment, string action, string actor, string? detail = null) =>
        agenda.Add(new AppointmentEvent { ShopId = appointment.ShopId, AppointmentId = appointment.Id,
            Action = action, Actor = actor, Detail = detail, AtUtc = DateTime.UtcNow });

    private static AppointmentView View(Appointment appointment, bool privateData = false) =>
        new(appointment.Id, appointment.BarberId, appointment.ServiceId, appointment.ServiceName, appointment.CustomerName,
            appointment.Price, appointment.Status, appointment.PresenceConfirmed,
            DateTime.SpecifyKind(appointment.StartUtc, DateTimeKind.Utc),
            DateTime.SpecifyKind(appointment.EndUtc.AddMinutes(-appointment.BufferMinutes), DateTimeKind.Utc),
            privateData ? appointment.Contact : null);
}
