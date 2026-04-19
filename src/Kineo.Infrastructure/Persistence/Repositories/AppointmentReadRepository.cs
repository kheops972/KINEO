using Kineo.Application.Abstractions;
using Kineo.Application.Abstractions.Repositories;
using Kineo.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Kineo.Infrastructure.Persistence.Repositories;

public sealed class AppointmentReadRepository : IAppointmentReadRepository
{
    private readonly IApplicationDbContext _db;

    public AppointmentReadRepository(IApplicationDbContext db) => _db = db;

    public async Task<IReadOnlyList<Appointment>> ListForPractitionerAsync(Guid practitionerProfileId, CancellationToken cancellationToken = default)
    {
        return await _db.Appointments.AsNoTracking()
            .Where(a => a.PractitionerProfileId == practitionerProfileId)
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Appointment>> ListForPatientAsync(Guid patientProfileId, CancellationToken cancellationToken = default)
    {
        return await _db.Appointments.AsNoTracking()
            .Where(a => a.PatientProfileId == patientProfileId)
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync(cancellationToken);
    }
}
