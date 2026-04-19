using Kineo.Application.DTOs.Availability;

namespace Kineo.Application.Services;

public interface IAvailabilitySlotService
{
    Task<AvailabilitySlotDto> CreateForPractitionerAsync(Guid practitionerUserId, CreateAvailabilitySlotRequest request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AvailabilitySlotDto>> ListOpenAsync(Guid practitionerProfileId, CancellationToken cancellationToken = default);
}
