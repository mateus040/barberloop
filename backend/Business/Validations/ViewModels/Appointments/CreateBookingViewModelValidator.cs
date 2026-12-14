using Cadeira.Business.ViewModels.Appointments;
using FluentValidation;

namespace Cadeira.Business.Validations.ViewModels.Appointments;

public sealed class CreateBookingViewModelValidator : AbstractValidator<CreateBookingViewModel>
{
    public CreateBookingViewModelValidator()
    {
        RuleFor(x => x.CustomerName).RequiredText(100);
        RuleFor(x => x.Contact).RequiredText(254);
    }
}
