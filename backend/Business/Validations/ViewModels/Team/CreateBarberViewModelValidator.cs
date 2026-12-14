using Cadeira.Business.ViewModels.Team;
using FluentValidation;

namespace Cadeira.Business.Validations.ViewModels.Team;

public sealed class CreateBarberViewModelValidator : AbstractValidator<CreateBarberViewModel>
{
    public CreateBarberViewModelValidator()
    {
        RuleFor(x => x.Name).RequiredText(100);
    }
}
