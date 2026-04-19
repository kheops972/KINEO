namespace Kineo.Application.DTOs.Availability;

public sealed class CreateAvailabilitySlotRequest
{
    public DateTimeOffset StartUtc { get; set; }
    public DateTimeOffset EndUtc { get; set; }
}
