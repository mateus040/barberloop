using Cadeira.Business.ViewModels.Shops;
using FluentValidation;

namespace Cadeira.Business.Validations.ViewModels.Shops;

public sealed class UpdateShopViewModelValidator : AbstractValidator<UpdateShopViewModel>
{
    public UpdateShopViewModelValidator()
    {
        RuleFor(x => x.Name).RequiredText(100);
        RuleFor(x => x.Address).RequiredText(250);
    }
}
