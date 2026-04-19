namespace Kineo.Application.DTOs.Exercises;

public sealed class CreateExerciseTemplateRequest
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Instructions { get; set; }
}
