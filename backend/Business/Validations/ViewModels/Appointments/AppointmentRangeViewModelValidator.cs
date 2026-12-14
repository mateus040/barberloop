using Cadeira.Business.Resources;
using Cadeira.Business.ViewModels.Appointments;
using FluentValidation;

namespace Cadeira.Business.Validations.ViewModels.Appointments;

public sealed class AppointmentRangeViewModelValidator : AbstractValidator<AppointmentRangeViewModel>
{
    public AppointmentRangeViewModelValidator()
    {
        RuleFor(x => x.To)
            .Must((range, to) => range.From < to && to - range.From <= TimeSpan.FromDays(93))
            .WithErrorCode("invalid_range")
            .WithMessage(_ => ValidationMessages.InvalidRange);
    }
}
