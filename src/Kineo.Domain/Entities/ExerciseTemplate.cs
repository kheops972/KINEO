using Kineo.Domain.Common;

namespace Kineo.Domain.Entities;

public class ExerciseTemplate : EntityBase
{
    public Guid PractitionerProfileId { get; set; }
    public PractitionerProfile PractitionerProfile { get; set; } = null!;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Instructions { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    public ICollection<ExerciseReminder> ExerciseReminders { get; set; } = new List<ExerciseReminder>();
}
