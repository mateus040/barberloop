using Cadeira.Business.ViewModels.Appointments;
using Cadeira.Domain;
using FluentValidation;

namespace Cadeira.Business.Validations.ViewModels.Appointments;

public sealed class ChangeAppointmentStatusViewModelValidator : AbstractValidator<ChangeAppointmentStatusViewModel>
{
    public ChangeAppointmentStatusViewModelValidator()
    {
        RuleFor(x => x.Reason)
            .RequiredText(200)
            .When(x => x.Status == AppointmentStatus.Cancelled);
    }
}
