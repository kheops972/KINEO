using FluentValidation;
using Kineo.Application.DTOs.Appointments;

namespace Kineo.Application.Validators;

public sealed class CreateAppointmentRequestValidator : AbstractValidator<CreateAppointmentRequest>
{
    public CreateAppointmentRequestValidator()
    {
        RuleFor(x => x.AvailabilitySlotId).NotEmpty();
    }
}
