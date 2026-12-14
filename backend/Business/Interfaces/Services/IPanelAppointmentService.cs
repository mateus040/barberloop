using Cadeira.Business.Security;
using Cadeira.Business.ViewModels.Appointments;

namespace Cadeira.Business.Interfaces.Services;

public interface IPanelAppointmentService
{
    Task<IReadOnlyList<AppointmentViewModel>> ListAsync(
        StaffIdentity staff, AppointmentRangeViewModel range, CancellationToken ct);

    Task<IReadOnlyList<AppointmentExportRow>> ExportAsync(
        StaffIdentity staff, AppointmentRangeViewModel range, CancellationToken ct);

    Task<AppointmentViewModel> BookAtDeskAsync(
        StaffIdentity staff, CreateBookingViewModel input, string token, string key, CancellationToken ct);

    Task<AppointmentViewModel> ChangeStatusAsync(
        StaffIdentity staff, Guid id, ChangeAppointmentStatusViewModel input, CancellationToken ct);

    Task<AppointmentViewModel> RescheduleAsync(
        StaffIdentity staff, Guid id, RescheduleAppointmentViewModel input, CancellationToken ct);
}
