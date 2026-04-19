namespace Kineo.Application.DTOs.Availability;

public sealed class AvailabilitySlotDto
{
    public Guid Id { get; set; }
    public Guid PractitionerProfileId { get; set; }
    public DateTimeOffset StartUtc { get; set; }
    public DateTimeOffset EndUtc { get; set; }
    public bool IsBooked { get; set; }
}
