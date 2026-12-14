using Cadeira.Business.ViewModels;

namespace Cadeira.Business.Interfaces.Services;

public interface IAppointmentService
{
    Task<AppointmentView> BookOnlineAsync(string slug, Booking input, string token, string key, CancellationToken ct);
    Task<AppointmentView> GetOnlineAsync(string slug, Guid id, string token, CancellationToken ct);
    Task<AppointmentView> CancelOnlineAsync(string slug, Guid id, string token, CancellationToken ct);
    Task<AppointmentView> ConfirmOnlineAsync(string slug, Guid id, string token, CancellationToken ct);
    Task<AppointmentView> RescheduleOnlineAsync(string slug, Guid id, Move input, string token, CancellationToken ct);
    Task<IReadOnlyList<AppointmentView>> ListAsync(StaffIdentity staff, DateTimeOffset from, DateTimeOffset to, CancellationToken ct);
    Task<IReadOnlyList<AppointmentExportRow>> ExportAsync(StaffIdentity staff, DateTimeOffset from, DateTimeOffset to, CancellationToken ct);
    Task<AppointmentView> BookAtDeskAsync(StaffIdentity staff, Booking input, string token, string key, CancellationToken ct);
    Task<AppointmentView> ChangeStatusAsync(StaffIdentity staff, Guid id, StatusInput input, CancellationToken ct);
    Task<AppointmentView> RescheduleAsync(StaffIdentity staff, Guid id, Move input, CancellationToken ct);
}
