using Cadeira.Business.Interfaces.Services;
using Cadeira.Business.Rules;
using Cadeira.Business.Security;
using Cadeira.Business.Validations;
using Cadeira.Business.ViewModels.Appointments;
using Cadeira.Data.Interfaces;
using Cadeira.Domain;
using FluentValidation;

namespace Cadeira.Business.Services.Appointments;

public sealed class PanelAppointmentService(
    StaffAccess access,
    AppointmentBooking booking,
    IAgendaRepository agenda,
    IValidator<AppointmentRangeViewModel> rangeValidator,
    IValidator<ChangeAppointmentStatusViewModel> statusValidator) : IPanelAppointmentService
{
    public async Task<IReadOnlyList<AppointmentViewModel>> ListAsync(
        StaffIdentity staff, AppointmentRangeViewModel range, CancellationToken ct)
    {
        var member = await access.GetAsync(staff, ct);
        var appointments = await ReadRangeAsync(member, range, ct);

        return appointments.Select(appointment => AppointmentViewModel.From(appointment, includeContact: true)).ToArray();
    }

    public async Task<IReadOnlyList<AppointmentExportRow>> ExportAsync(
        StaffIdentity staff, AppointmentRangeViewModel range, CancellationToken ct)
    {
        var member = await access.GetAsync(staff, ct);
        StaffAccess.RequireOwner(member);

        var appointments = await ReadRangeAsync(member, range, ct);
        return appointments.Select(AppointmentExportRow.From).ToArray();
    }

    public async Task<AppointmentViewModel> BookAtDeskAsync(
        StaffIdentity staff, CreateBookingViewModel input, string token, string key, CancellationToken ct)
    {
        var member = await access.GetAsync(staff, ct);
        StaffAccess.RequireOperations(member);

        var appointment = await booking.CreateAsync(member.ShopId, input, token, key, member.Id.ToString(), false, ct);
        return AppointmentViewModel.From(appointment, includeContact: true);
    }

    public Task<AppointmentViewModel> ChangeStatusAsync(
        StaffIdentity staff, Guid id, ChangeAppointmentStatusViewModel input, CancellationToken ct) =>
        access.WriteAsync(staff, async member =>
        {
            var appointment = await booking.FindAsync(member.ShopId, id, ct);
            StaffAccess.RequireAppointmentScope(member, appointment.BarberId);
            AgendaRules.Transition(appointment, input.Status, DateTime.UtcNow);
            statusValidator.ValidateInput(input);

            var reason = input.Status == AppointmentStatus.Cancelled ? input.Reason!.Trim() : null;
            booking.AddEvent(appointment, input.Status.ToString(), member.Id.ToString(), reason);

            return AppointmentViewModel.From(appointment, includeContact: true);
        }, ct);

    public Task<AppointmentViewModel> RescheduleAsync(
        StaffIdentity staff, Guid id, RescheduleAppointmentViewModel input, CancellationToken ct) =>
        access.WriteAsync(staff, async member =>
        {
            StaffAccess.RequireOperations(member);

            var appointment = await booking.FindAsync(member.ShopId, id, ct);
            await booking.MoveAsync(appointment, input, member.Id.ToString(), false, ct);

            return AppointmentViewModel.From(appointment, includeContact: true);
        }, ct);

    private Task<List<Appointment>> ReadRangeAsync(Member member, AppointmentRangeViewModel range, CancellationToken ct)
    {
        rangeValidator.ValidateInput(range);
        return agenda.ListAppointmentsAsync(
            member.ShopId, range.From.UtcDateTime, range.To.UtcDateTime, member.Role == "Barber", member.BarberId, ct);
    }
}
