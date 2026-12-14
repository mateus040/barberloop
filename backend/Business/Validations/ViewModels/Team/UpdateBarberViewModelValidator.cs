using Cadeira.Business.ViewModels.Team;
using FluentValidation;

namespace Cadeira.Business.Validations.ViewModels.Team;

public sealed class UpdateBarberViewModelValidator : AbstractValidator<UpdateBarberViewModel>
{
    public UpdateBarberViewModelValidator()
    {
        RuleFor(x => x.Name).RequiredText(100);
    }
}
