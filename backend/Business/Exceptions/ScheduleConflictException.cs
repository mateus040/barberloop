namespace Cadeira.Business.Exceptions;

public sealed class ScheduleConflictException(string message, Guid[] affected) : Exception(message)
{
    public IReadOnlyList<Guid> Affected { get; } = affected;
}
