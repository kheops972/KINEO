using FluentValidation;
using Kineo.Application.DTOs.Availability;

namespace Kineo.Application.Validators;

public sealed class CreateAvailabilitySlotRequestValidator : AbstractValidator<CreateAvailabilitySlotRequest>
{
    public CreateAvailabilitySlotRequestValidator()
    {
        RuleFor(x => x.StartUtc).LessThan(x => x.EndUtc);
    }
}
