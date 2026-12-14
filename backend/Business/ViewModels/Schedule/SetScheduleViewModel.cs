namespace Cadeira.Business.ViewModels.Schedule;

public sealed record SetScheduleViewModel(Guid? BarberId, ShiftPeriodViewModel[] Periods);

public sealed record ShiftPeriodViewModel(DayOfWeek Day, TimeOnly Start, TimeOnly End);
