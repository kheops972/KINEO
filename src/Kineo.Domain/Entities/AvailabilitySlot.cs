using Kineo.Domain.Common;

namespace Kineo.Domain.Entities;

public class AvailabilitySlot : EntityBase
{
    public Guid PractitionerProfileId { get; set; }
    public PractitionerProfile PractitionerProfile { get; set; } = null!;
    public DateTimeOffset StartUtc { get; set; }
    public DateTimeOffset EndUtc { get; set; }
    public bool IsBooked { get; set; }

    public Appointment? Appointment { get; set; }
}
