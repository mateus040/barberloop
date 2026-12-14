using Cadeira.Business.ViewModels.Appointments;

namespace Cadeira.Business.Interfaces.Services;

public interface IPublicAppointmentService
{
    Task<AppointmentViewModel> BookAsync(
        string slug, CreateBookingViewModel input, string token, string key, CancellationToken ct);

    Task<AppointmentViewModel> GetAsync(string slug, Guid id, string token, CancellationToken ct);
    Task<AppointmentViewModel> CancelAsync(string slug, Guid id, string token, CancellationToken ct);
    Task<AppointmentViewModel> ConfirmAsync(string slug, Guid id, string token, CancellationToken ct);

    Task<AppointmentViewModel> RescheduleAsync(
        string slug, Guid id, RescheduleAppointmentViewModel input, string token, CancellationToken ct);
}
