using Cadeira.Business.Resources;
using Cadeira.Business.Rules;
using Cadeira.Business.ViewModels.Schedule;
using FluentValidation;

namespace Cadeira.Business.Validations.ViewModels.Schedule;

public sealed class CreateBlockViewModelValidator : AbstractValidator<CreateBlockViewModel>
{
    internal const string ReasonRuleSet = "Reason";

    public CreateBlockViewModelValidator()
    {
        ClassLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.Start)
            .Must(start => AgendaRules.IsBookingDateSupported(start.UtcDateTime))
            .WithErrorCode("invalid_date")
            .WithMessage(_ => ValidationMessages.InvalidDate);

        RuleFor(x => x.End)
            .Must((input, end) => end > input.Start && end.UtcDateTime <= input.Start.UtcDateTime.AddDays(90))
            .WithErrorCode("invalid_block")
            .WithMessage(_ => ValidationMessages.InvalidBlock);

        RuleSet(ReasonRuleSet, () => RuleFor(x => x.Reason).RequiredText(200));
    }
}
