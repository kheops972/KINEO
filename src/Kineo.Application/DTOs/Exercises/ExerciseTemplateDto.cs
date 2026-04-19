namespace Kineo.Application.DTOs.Exercises;

public sealed class ExerciseTemplateDto
{
    public Guid Id { get; set; }
    public Guid PractitionerProfileId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Instructions { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}
