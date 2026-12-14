namespace Cadeira.Business;

public sealed class ScheduleConflictException(string message, Guid[] affected) : Exception(message)
{
    public IReadOnlyList<Guid> Affected { get; } = affected;
}
