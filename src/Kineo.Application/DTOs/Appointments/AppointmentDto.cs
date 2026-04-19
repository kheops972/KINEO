using Kineo.Domain.Enums;

namespace Kineo.Application.DTOs.Appointments;

public sealed class AppointmentDto
{
    public Guid Id { get; set; }
    public Guid AvailabilitySlotId { get; set; }
    public Guid PractitionerProfileId { get; set; }
    public Guid PatientProfileId { get; set; }
    public AppointmentStatus Status { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}
