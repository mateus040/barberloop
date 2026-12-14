namespace Cadeira.Domain;

public sealed record Calendar(
    IReadOnlyList<Shift> Shifts,
    IReadOnlyList<Block> Blocks,
    IReadOnlyList<Appointment> Appointments);
