using Kineo.Application.Abstractions;
using Kineo.Application.DTOs.Exercises;
using Kineo.Domain.Entities;
using Kineo.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Kineo.Application.Services;

public sealed class ExerciseTemplateService : IExerciseTemplateService
{
    private readonly IApplicationDbContext _db;

    public ExerciseTemplateService(IApplicationDbContext db) => _db = db;

    public async Task<IReadOnlyList<ExerciseTemplateDto>> ListMineAsync(Guid practitionerUserId, CancellationToken cancellationToken = default)
    {
        var practitionerId = await _db.Users.AsNoTracking()
            .Where(u => u.Id == practitionerUserId && u.Role == UserRole.Practitioner)
            .Select(u => u.PractitionerProfile!.Id)
            .SingleAsync(cancellationToken);

        return await _db.ExerciseTemplates.AsNoTracking()
            .Where(t => t.PractitionerProfileId == practitionerId)
            .OrderByDescending(t => t.CreatedAt)
            .Select(t => new ExerciseTemplateDto
            {
                Id = t.Id,
                PractitionerProfileId = t.PractitionerProfileId,
                Name = t.Name,
                Description = t.Description,
                Instructions = t.Instructions,
                CreatedAt = t.CreatedAt
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<ExerciseTemplateDto> CreateAsync(Guid practitionerUserId, CreateExerciseTemplateRequest request, CancellationToken cancellationToken = default)
    {
        var practitioner = await _db.Users
            .Include(u => u.PractitionerProfile)
            .SingleAsync(u => u.Id == practitionerUserId, cancellationToken);

        if (practitioner.Role != UserRole.Practitioner || practitioner.PractitionerProfile is null)
        {
            throw new InvalidOperationException("Only practitioners can create exercise templates.");
        }

        var entity = new ExerciseTemplate
        {
            PractitionerProfileId = practitioner.PractitionerProfile.Id,
            Name = request.Name.Trim(),
            Description = request.Description?.Trim(),
            Instructions = request.Instructions?.Trim()
        };

        _db.ExerciseTemplates.Add(entity);
        await _db.SaveChangesAsync(cancellationToken);

        return new ExerciseTemplateDto
        {
            Id = entity.Id,
            PractitionerProfileId = entity.PractitionerProfileId,
            Name = entity.Name,
            Description = entity.Description,
            Instructions = entity.Instructions,
            CreatedAt = entity.CreatedAt
        };
    }
}
