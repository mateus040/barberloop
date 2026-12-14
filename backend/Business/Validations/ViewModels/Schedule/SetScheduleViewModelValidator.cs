using Cadeira.Business.Resources;
using Cadeira.Business.ViewModels.Schedule;
using FluentValidation;

namespace Cadeira.Business.Validations.ViewModels.Schedule;

public sealed class SetScheduleViewModelValidator : AbstractValidator<SetScheduleViewModel>
{
    public SetScheduleViewModelValidator()
    {
        RuleFor(x => x.Periods)
            .Cascade(CascadeMode.Stop)
            .Must(periods => periods is { Length: <= 35 })
            .WithErrorCode("invalid_schedule")
            .WithMessage(_ => ValidationMessages.InvalidScheduleCount)
            .Must(HasValidPeriods)
            .WithErrorCode("invalid_schedule")
            .WithMessage(_ => ValidationMessages.InvalidSchedulePeriods);
    }

    private static bool HasValidPeriods(ShiftPeriodViewModel[] periods)
    {
        if (periods.Any(period => period is null)) return false;

        foreach (var day in periods.GroupBy(period => period.Day))
        {
            if (!Enum.IsDefined(day.Key)) return false;

            var lastEnd = TimeOnly.MinValue;
            foreach (var period in day.OrderBy(period => period.Start))
            {
                if (period.End <= period.Start || period.Start < lastEnd) return false;
                lastEnd = period.End;
            }
        }

        return true;
    }
}
