using Cadeira.Business.Resources;
using Cadeira.Business.ViewModels.Catalog;
using FluentValidation;

namespace Cadeira.Business.Validations.ViewModels.Catalog;

public sealed class SaveServiceViewModelValidator : AbstractValidator<SaveServiceViewModel>
{
    public SaveServiceViewModelValidator()
    {
        RuleFor(x => x.Minutes)
            .InclusiveBetween(5, 360)
            .WithErrorCode("invalid_service")
            .WithMessage(_ => ValidationMessages.InvalidService);

        RuleFor(x => x.BufferMinutes)
            .InclusiveBetween(0, 120)
            .WithErrorCode("invalid_service")
            .WithMessage(_ => ValidationMessages.InvalidService);

        RuleFor(x => x.Price)
            .Must(price => price is >= 0 and <= 9999999999.99m && decimal.Round(price, 2) == price)
            .WithErrorCode("invalid_service")
            .WithMessage(_ => ValidationMessages.InvalidService);

        RuleFor(x => x.Name).RequiredText(100);
    }
}
