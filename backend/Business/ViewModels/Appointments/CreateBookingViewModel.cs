namespace Cadeira.Business.ViewModels.Appointments;

public sealed record CreateBookingViewModel(
    Guid ServiceId,
    Guid? BarberId,
    DateTimeOffset Start,
    string CustomerName,
    string Contact);
