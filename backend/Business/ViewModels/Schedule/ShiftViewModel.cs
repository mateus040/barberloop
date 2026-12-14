using Cadeira.Domain;

namespace Cadeira.Business.ViewModels.Schedule;

public sealed record ShiftViewModel(
    Guid Id,
    Guid ShopId,
    Guid? BarberId,
    DayOfWeek Day,
    TimeOnly Start,
    TimeOnly End)
{
    internal static ShiftViewModel From(Shift shift) =>
        new(shift.Id, shift.ShopId, shift.BarberId, shift.Day, shift.Start, shift.End);
}
