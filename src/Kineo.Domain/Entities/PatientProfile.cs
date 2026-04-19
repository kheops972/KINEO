using Kineo.Domain.Common;

namespace Kineo.Domain.Entities;

public class PatientProfile : EntityBase
{
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    public string DisplayName { get; set; } = string.Empty;
    public DateOnly? DateOfBirth { get; set; }

    public ICollection<Appointment> PatientAppointments { get; set; } = new List<Appointment>();
    public ICollection<ExerciseReminder> ExerciseReminders { get; set; } = new List<ExerciseReminder>();
}
