using Cadeira.Business.Resources;
using Cadeira.Business.ViewModels.Subscriptions;
using FluentValidation;

namespace Cadeira.Business.Validations.ViewModels.Subscriptions;

public sealed class SimulatePlanViewModelValidator : AbstractValidator<SimulatePlanViewModel>
{
    public SimulatePlanViewModelValidator()
    {
        RuleFor(x => x.Plan)
            .IsInEnum()
            .WithErrorCode("invalid_plan")
            .WithMessage(_ => ValidationMessages.InvalidPlan);
    }
}
