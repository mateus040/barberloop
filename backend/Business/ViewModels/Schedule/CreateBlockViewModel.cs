namespace Cadeira.Business.ViewModels.Schedule;

public sealed record CreateBlockViewModel(Guid? BarberId, DateTimeOffset Start, DateTimeOffset End, string Reason);
