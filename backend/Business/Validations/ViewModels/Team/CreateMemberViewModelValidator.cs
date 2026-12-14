using Cadeira.Business.Resources;
using Cadeira.Business.ViewModels.Team;
using FluentValidation;

namespace Cadeira.Business.Validations.ViewModels.Team;

public sealed class CreateMemberViewModelValidator : AbstractValidator<CreateMemberViewModel>
{
    public CreateMemberViewModelValidator()
    {
        RuleFor(x => x.Email).ValidEmail();
        RuleFor(x => x.Password).ValidPassword();

        RuleFor(x => x.Role)
            .Must(role => role is "Barber" or "Reception")
            .WithErrorCode("invalid_role")
            .WithMessage(_ => ValidationMessages.InvalidRole);

        RuleFor(x => x.BarberId)
            .Null()
            .WithErrorCode("invalid_barber")
            .WithMessage(_ => ValidationMessages.ReceptionWithBarber)
            .When(x => x.Role == "Reception");
    }
}
