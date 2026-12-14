using Cadeira.Domain;

namespace Cadeira.Business.ViewModels.Appointments;

public sealed record ChangeAppointmentStatusViewModel(AppointmentStatus Status, string? Reason);
