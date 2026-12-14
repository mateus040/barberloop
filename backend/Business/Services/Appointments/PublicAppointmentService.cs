using Cadeira.Business.Exceptions;
using Cadeira.Business.Interfaces.Services;
using Cadeira.Business.Resources;
using Cadeira.Business.Rules;
using Cadeira.Business.ViewModels.Appointments;
using Cadeira.Data.Interfaces;
using Cadeira.Domain;

namespace Cadeira.Business.Services.Appointments;

public sealed class PublicAppointmentService(
    AppointmentBooking booking,
    IShopRepository shops,
    IShopUnitOfWork unitOfWork) : IPublicAppointmentService
{
    private const string PublicActor = "public";

    public async Task<AppointmentViewModel> BookAsync(
        string slug, CreateBookingViewModel input, string token, string key, CancellationToken ct)
    {
        var shop = await shops.FindBySlugAsync(slug, true, ct) ?? throw RuleException.NotFound();
        var appointment = await booking.CreateAsync(shop.Id, input, token, key, PublicActor, true, ct);

        return AppointmentViewModel.From(appointment);
    }

    public async Task<AppointmentViewModel> GetAsync(string slug, Guid id, string token, CancellationToken ct)
    {
        var shop = await shops.FindBySlugAsync(slug, false, ct) ?? throw RuleException.NotFound();
        var appointment = await booking.FindOwnedAsync(shop.Id, id, token, ct);

        return AppointmentViewModel.From(appointment);
    }

    public Task<AppointmentViewModel> CancelAsync(string slug, Guid id, string token, CancellationToken ct) =>
        ChangeAsync(slug, id, token, appointment =>
        {
            if (appointment.StartUtc < DateTime.UtcNow.AddHours(2))
                throw RuleException.Conflict(ApiMessages.CancellationTooLate);

            if (appointment.Status != AppointmentStatus.Cancelled)
            {
                AgendaRules.Transition(appointment, AppointmentStatus.Cancelled, DateTime.UtcNow);
                booking.AddEvent(appointment, "Cancelled", PublicActor);
            }

            return Task.CompletedTask;
        }, ct);

    public Task<AppointmentViewModel> ConfirmAsync(string slug, Guid id, string token, CancellationToken ct) =>
        ChangeAsync(slug, id, token, appointment =>
        {
            if (appointment.Status != AppointmentStatus.Scheduled || appointment.StartUtc <= DateTime.UtcNow)
                throw RuleException.Conflict(ApiMessages.CannotConfirm);

            if (!appointment.PresenceConfirmed)
            {
                appointment.PresenceConfirmed = true;
                booking.AddEvent(appointment, "PresenceConfirmed", PublicActor);
            }

            return Task.CompletedTask;
        }, ct);

    public Task<AppointmentViewModel> RescheduleAsync(
        string slug, Guid id, RescheduleAppointmentViewModel input, string token, CancellationToken ct) =>
        ChangeAsync(slug, id, token, appointment => booking.MoveAsync(appointment, input, PublicActor, true, ct), ct);

    private async Task<AppointmentViewModel> ChangeAsync(
        string slug, Guid id, string token, Func<Appointment, Task> change, CancellationToken ct)
    {
        var shop = await shops.FindBySlugAsync(slug, false, ct) ?? throw RuleException.NotFound();

        return await unitOfWork.InTransactionAsync(shop.Id, async () =>
        {
            var appointment = await booking.FindOwnedAsync(shop.Id, id, token, ct);
            await change(appointment);

            return AppointmentViewModel.From(appointment);
        }, ct);
    }
}
