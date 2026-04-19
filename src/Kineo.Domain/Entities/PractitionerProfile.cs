using Kineo.Domain.Common;

namespace Kineo.Domain.Entities;

public class PractitionerProfile : EntityBase
{
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    public string DisplayName { get; set; } = string.Empty;
    public string? Bio { get; set; }
    public string? LicenseNumber { get; set; }

    public ICollection<AvailabilitySlot> AvailabilitySlots { get; set; } = new List<AvailabilitySlot>();
    public ICollection<Appointment> PractitionerAppointments { get; set; } = new List<Appointment>();
    public ICollection<ExerciseTemplate> ExerciseTemplates { get; set; } = new List<ExerciseTemplate>();
}
