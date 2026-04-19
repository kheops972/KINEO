using FluentValidation;
using Kineo.Application.DTOs.Exercises;

namespace Kineo.Application.Validators;

public sealed class CreateExerciseTemplateRequestValidator : AbstractValidator<CreateExerciseTemplateRequest>
{
    public CreateExerciseTemplateRequestValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Description).MaximumLength(4000);
        RuleFor(x => x.Instructions).MaximumLength(8000);
    }
}
