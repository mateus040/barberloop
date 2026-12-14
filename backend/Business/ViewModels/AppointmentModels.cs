using Cadeira.Domain;

namespace Cadeira.Business.ViewModels;

public sealed record Booking(Guid ServiceId, Guid? BarberId, DateTimeOffset Start, string CustomerName, string Contact);
public sealed record Move(Guid BarberId, DateTimeOffset Start);
public sealed record StatusInput(AppointmentStatus Status, string? Reason);
public sealed record AppointmentView(Guid Id, Guid BarberId, Guid ServiceId, string ServiceName, string CustomerName,
    decimal Price, AppointmentStatus Status, bool PresenceConfirmed, DateTime Start, DateTime End, string? Contact);
public sealed record AppointmentExportRow(DateTime StartUtc, string CustomerName, string Contact,
    string ServiceName, decimal Price, AppointmentStatus Status);
