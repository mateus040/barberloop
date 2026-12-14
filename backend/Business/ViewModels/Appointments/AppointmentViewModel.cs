using Cadeira.Domain;

namespace Cadeira.Business.ViewModels.Appointments;

public sealed record AppointmentViewModel(
    Guid Id,
    Guid BarberId,
    Guid ServiceId,
    string ServiceName,
    string CustomerName,
    decimal Price,
    AppointmentStatus Status,
    bool PresenceConfirmed,
    DateTime Start,
    DateTime End,
    string? Contact)
{
    internal static AppointmentViewModel From(Appointment appointment, bool includeContact = false) => new(
        appointment.Id,
        appointment.BarberId,
        appointment.ServiceId,
        appointment.ServiceName,
        appointment.CustomerName,
        appointment.Price,
        appointment.Status,
        appointment.PresenceConfirmed,
        DateTime.SpecifyKind(appointment.StartUtc, DateTimeKind.Utc),
        DateTime.SpecifyKind(appointment.EndUtc.AddMinutes(-appointment.BufferMinutes), DateTimeKind.Utc),
        includeContact ? appointment.Contact : null);
}
