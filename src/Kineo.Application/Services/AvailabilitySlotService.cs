using Kineo.Application.Abstractions;
using Kineo.Application.DTOs.Availability;
using Kineo.Domain.Entities;
using Kineo.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Kineo.Application.Services;

public sealed class AvailabilitySlotService : IAvailabilitySlotService
{
    private readonly IApplicationDbContext _db;

    public AvailabilitySlotService(IApplicationDbContext db) => _db = db;

    public async Task<AvailabilitySlotDto> CreateForPractitionerAsync(Guid practitionerUserId, CreateAvailabilitySlotRequest request, CancellationToken cancellationToken = default)
    {
        var practitioner = await _db.Users
            .Include(u => u.PractitionerProfile)
            .SingleAsync(u => u.Id == practitionerUserId, cancellationToken);

        if (practitioner.Role != UserRole.Practitioner || practitioner.PractitionerProfile is null)
        {
            throw new InvalidOperationException("Only practitioners can create availability slots.");
        }

        var entity = new AvailabilitySlot
        {
            PractitionerProfileId = practitioner.PractitionerProfile.Id,
            StartUtc = request.StartUtc,
            EndUtc = request.EndUtc,
            IsBooked = false
        };

        _db.AvailabilitySlots.Add(entity);
        await _db.SaveChangesAsync(cancellationToken);

        return new AvailabilitySlotDto
        {
            Id = entity.Id,
            PractitionerProfileId = entity.PractitionerProfileId,
            StartUtc = entity.StartUtc,
            EndUtc = entity.EndUtc,
            IsBooked = entity.IsBooked
        };
    }

    public async Task<IReadOnlyList<AvailabilitySlotDto>> ListOpenAsync(Guid practitionerProfileId, CancellationToken cancellationToken = default)
    {
        return await _db.AvailabilitySlots.AsNoTracking()
            .Where(s => s.PractitionerProfileId == practitionerProfileId && !s.IsBooked)
            .OrderBy(s => s.StartUtc)
            .Select(s => new AvailabilitySlotDto
            {
                Id = s.Id,
                PractitionerProfileId = s.PractitionerProfileId,
                StartUtc = s.StartUtc,
                EndUtc = s.EndUtc,
                IsBooked = s.IsBooked
            })
            .ToListAsync(cancellationToken);
    }
}
