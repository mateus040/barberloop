using Cadeira.Business.ViewModels.Auth;
using FluentValidation;

namespace Cadeira.Business.Validations.ViewModels.Auth;

public sealed class RegisterViewModelValidator : AbstractValidator<RegisterViewModel>
{
    public RegisterViewModelValidator()
    {
        RuleFor(x => x.Slug).ValidSlug();
        RuleFor(x => x.Email).ValidEmail();
        RuleFor(x => x.Password).ValidPassword();
        RuleFor(x => x.Name).RequiredText(100);
        RuleFor(x => x.Address).RequiredText(250);
    }
}
