namespace Cadeira.Business.ViewModels.Appointments;

public sealed record RescheduleAppointmentViewModel(Guid BarberId, DateTimeOffset Start);
