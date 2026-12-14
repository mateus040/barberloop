using Cadeira.Business.ViewModels.Auth;
using FluentValidation;

namespace Cadeira.Business.Validations.ViewModels.Auth;

public sealed class LoginViewModelValidator : AbstractValidator<LoginViewModel>
{
    public LoginViewModelValidator()
    {
        RuleFor(x => x.Slug).ValidSlug();
        RuleFor(x => x.Email).ValidEmail();
        RuleFor(x => x.Password).ValidPassword();
    }
}
