using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Cadeira.Business.Exceptions;
using Cadeira.Business.Resources;
using Cadeira.Business.Rules;
using Cadeira.Business.Validations;
using Cadeira.Business.ViewModels.Appointments;
using Cadeira.Data.Interfaces;
using Cadeira.Domain;
using FluentValidation;

namespace Cadeira.Business.Services.Appointments;

public sealed class AppointmentBooking(
    IShopRepository shops,
    ICatalogRepository catalog,
    IAgendaRepository agenda,
    IShopUnitOfWork unitOfWork,
    IValidator<CreateBookingViewModel> validator)
{
    public Task<Appointment> CreateAsync(
        Guid shopId, CreateBookingViewModel input, string token, string key, string actor, bool online,
        CancellationToken ct)
    {
        RequireToken(token);
        if (!ViewModelValidation.IsRequiredText(key, 80))
            throw new RuleException("invalid_input", ValidationMessages.RequiredText(80));

        key = key.Trim();
        validator.ValidateInput(input);

        // Existing reservations store a hash of this envelope and the serialized input property order.
        var fingerprint = Hash(JsonSerializer.Serialize(new { input, token, online }));
        return unitOfWork.InTransactionAsync(shopId, async () =>
        {
            var existing = await agenda.FindByRequestKeyAsync(shopId, key, ct);
            if (existing is not null)
            {
                if (existing.RequestHash != fingerprint)
                    throw RuleException.Conflict(ApiMessages.IdempotencyKeyReused);
                return existing;
            }

            var shop = await shops.GetAsync(shopId, ct);
            await EnsureAcceptsBookingsAsync(shop, DateTime.UtcNow, online, ApiMessages.BookingsPaused, ct);

            var service = await catalog.FindServiceAsync(shopId, input.ServiceId, online, ct)
                ?? throw RuleException.NotFound();
            var start = input.Start.UtcDateTime;
            AgendaRules.EnsureBookingDate(start);

            var minutes = service.Minutes + service.BufferMinutes;
            var end = start.AddMinutes(minutes);
            var calendar = await agenda.ReadCalendarAsync(shopId, start, end, ct);
            var barbers = await catalog.ListEligibleBarbersAsync(shopId, service.Id, input.BarberId, ct);
            var assigned = barbers.Order().FirstOrDefault(
                id => AgendaRules.Fits(shop, calendar, id, start, minutes, DateTime.UtcNow, online));

            if (assigned == Guid.Empty)
                throw RuleException.Conflict(ApiMessages.SlotUnavailable);

            var appointment = new Appointment
            {
                ShopId = shopId,
                BarberId = assigned,
                ServiceId = service.Id,
                CustomerName = input.CustomerName.Trim(),
                Contact = input.Contact.Trim(),
                ServiceName = service.Name,
                Price = service.Price,
                Minutes = service.Minutes,
                BufferMinutes = service.BufferMinutes,
                StartUtc = start,
                EndUtc = end,
                ManageTokenHash = Hash(token),
                RequestKey = key,
                RequestHash = fingerprint
            };

            agenda.Add(appointment);
            AddEvent(appointment, "Booked", actor);
            return appointment;
        }, ct);
    }

    public async Task<Appointment> FindAsync(Guid shopId, Guid id, CancellationToken ct) =>
        await agenda.FindAppointmentAsync(shopId, id, ct) ?? throw RuleException.NotFound();

    public async Task<Appointment> FindOwnedAsync(Guid shopId, Guid id, string token, CancellationToken ct)
    {
        RequireToken(token);
        var appointment = await FindAsync(shopId, id, ct);

        if (!CryptographicOperations.FixedTimeEquals(
                Convert.FromHexString(appointment.ManageTokenHash), Convert.FromHexString(Hash(token))) ||
            appointment.StartUtc < DateTime.UtcNow.AddDays(-1))
            throw RuleException.NotFound();

        return appointment;
    }

    public async Task MoveAsync(
        Appointment appointment, RescheduleAppointmentViewModel input, string actor, bool online, CancellationToken ct)
    {
        var now = DateTime.UtcNow;
        if (appointment.Status != AppointmentStatus.Scheduled || appointment.StartUtc <= now ||
            (online && appointment.StartUtc < now.AddHours(2)))
            throw RuleException.Conflict(ApiMessages.CannotReschedule);

        var shop = await shops.GetAsync(appointment.ShopId, ct);
        await EnsureAcceptsBookingsAsync(shop, now, online, ApiMessages.RescheduleBookingsPaused, ct);

        if (!await catalog.IsEligibleAsync(shop.Id, appointment.ServiceId, input.BarberId, ct))
            throw RuleException.NotFound();

        var start = input.Start.UtcDateTime;
        AgendaRules.EnsureBookingDate(start);

        var minutes = appointment.Minutes + appointment.BufferMinutes;
        var end = start.AddMinutes(minutes);
        var calendar = await agenda.ReadCalendarAsync(shop.Id, start, end, ct);
        if (!AgendaRules.Fits(shop, calendar, input.BarberId, start, minutes, now, online, appointment.Id))
            throw RuleException.Conflict(ApiMessages.RescheduleSlotUnavailable);

        AddEvent(appointment, "Rescheduled", actor,
            $"{appointment.StartUtc:O} ({appointment.BarberId}) → {start:O} ({input.BarberId})");
        appointment.StartUtc = start;
        appointment.EndUtc = end;
        appointment.BarberId = input.BarberId;
        appointment.PresenceConfirmed = false;
    }

    public void AddEvent(Appointment appointment, string action, string actor, string? detail = null) =>
        agenda.Add(new AppointmentEvent
        {
            ShopId = appointment.ShopId,
            AppointmentId = appointment.Id,
            Action = action,
            Actor = actor,
            Detail = detail,
            AtUtc = DateTime.UtcNow
        });

    private async Task EnsureAcceptsBookingsAsync(
        Shop shop, DateTime now, bool online, string conflictMessage, CancellationToken ct)
    {
        var subscription = await shops.FindSubscriptionAsync(shop.Id, ct);
        if (!AgendaRules.CanBook(shop, subscription, now) || (online && (!shop.Published || shop.Paused)))
            throw RuleException.Conflict(conflictMessage);
    }

    private static void RequireToken(string token)
    {
        if (token.Length != 64 || !token.All(Uri.IsHexDigit)) throw RuleException.NotFound();
    }

    private static string Hash(string value) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value)));
}
