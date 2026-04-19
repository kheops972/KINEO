using Kineo.Domain.Common;

namespace Kineo.Domain.Entities;

public class ExerciseReminder : EntityBase
{
    public Guid PatientProfileId { get; set; }
    public PatientProfile PatientProfile { get; set; } = null!;

    public Guid ExerciseTemplateId { get; set; }
    public ExerciseTemplate ExerciseTemplate { get; set; } = null!;

    public DateTimeOffset ScheduledUtc { get; set; }
    public bool IsCompleted { get; set; }
}
