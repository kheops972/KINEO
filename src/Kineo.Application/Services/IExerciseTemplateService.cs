using Kineo.Application.DTOs.Exercises;

namespace Kineo.Application.Services;

public interface IExerciseTemplateService
{
    Task<IReadOnlyList<ExerciseTemplateDto>> ListMineAsync(Guid practitionerUserId, CancellationToken cancellationToken = default);
    Task<ExerciseTemplateDto> CreateAsync(Guid practitionerUserId, CreateExerciseTemplateRequest request, CancellationToken cancellationToken = default);
}
