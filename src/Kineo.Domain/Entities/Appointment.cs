using Kineo.Domain.Common;
using Kineo.Domain.Enums;

namespace Kineo.Domain.Entities;

public class Appointment : EntityBase
{
    public Guid AvailabilitySlotId { get; set; }
    public AvailabilitySlot AvailabilitySlot { get; set; } = null!;

    public Guid PractitionerProfileId { get; set; }
    public PractitionerProfile PractitionerProfile { get; set; } = null!;

    public Guid PatientProfileId { get; set; }
    public PatientProfile PatientProfile { get; set; } = null!;

    public AppointmentStatus Status { get; set; } = AppointmentStatus.Requested;
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}
