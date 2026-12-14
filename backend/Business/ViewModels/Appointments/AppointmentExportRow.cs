using Cadeira.Domain;

namespace Cadeira.Business.ViewModels.Appointments;

public sealed record AppointmentExportRow(
    DateTime StartUtc,
    string CustomerName,
    string Contact,
    string ServiceName,
    decimal Price,
    AppointmentStatus Status)
{
    internal static AppointmentExportRow From(Appointment appointment) => new(
        appointment.StartUtc, appointment.CustomerName, appointment.Contact,
        appointment.ServiceName, appointment.Price, appointment.Status);
}
