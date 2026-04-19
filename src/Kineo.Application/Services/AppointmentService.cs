using Kineo.Application.Abstractions;
using Kineo.Application.Abstractions.Repositories;
using Kineo.Application.DTOs.Appointments;
using Kineo.Domain.Entities;
using Kineo.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Kineo.Application.Services;

public sealed class AppointmentService : IAppointmentService
{
    private readonly IApplicationDbContext _db;
    private readonly IAppointmentReadRepository _appointments;

    public AppointmentService(IApplicationDbContext db, IAppointmentReadRepository appointments)
    {
        _db = db;
        _appointments = appointments;
    }

    public async Task<IReadOnlyList<AppointmentDto>> GetMineAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var user = await _db.Users.AsNoTracking()
            .Include(u => u.PractitionerProfile)
            .Include(u => u.PatientProfile)
            .SingleAsync(u => u.Id == userId, cancellationToken);

        if (user.Role == UserRole.Practitioner && user.PractitionerProfile is not null)
        {
            var items = await _appointments.ListForPractitionerAsync(user.PractitionerProfile.Id, cancellationToken);
            return items.Select(Map).ToList();
        }

        if (user.Role == UserRole.Patient && user.PatientProfile is not null)
        {
            var items = await _appointments.ListForPatientAsync(user.PatientProfile.Id, cancellationToken);
            return items.Select(Map).ToList();
        }

        return Array.Empty<AppointmentDto>();
    }

    public async Task<AppointmentDto?> CreateAsync(Guid patientUserId, CreateAppointmentRequest request, CancellationToken cancellationToken = default)
    {
        var patient = await _db.Users
            .Include(u => u.PatientProfile)
            .SingleAsync(u => u.Id == patientUserId, cancellationToken);

        if (patient.Role != UserRole.Patient || patient.PatientProfile is null)
        {
            throw new InvalidOperationException("Only patients can book appointments.");
        }

        var slot = await _db.AvailabilitySlots
            .Include(s => s.Appointment)
            .SingleOrDefaultAsync(s => s.Id == request.AvailabilitySlotId, cancellationToken);

        if (slot is null || slot.IsBooked || slot.Appointment is not null)
        {
            return null;
        }

        var appointment = new Appointment
        {
            AvailabilitySlotId = slot.Id,
            PractitionerProfileId = slot.PractitionerProfileId,
            PatientProfileId = patient.PatientProfile.Id,
            Status = AppointmentStatus.Confirmed
        };

        slot.IsBooked = true;
        _db.Appointments.Add(appointment);
        await _db.SaveChangesAsync(cancellationToken);

        return Map(appointment);
    }

    private static AppointmentDto Map(Appointment a) => new()
    {
        Id = a.Id,
        AvailabilitySlotId = a.AvailabilitySlotId,
        PractitionerProfileId = a.PractitionerProfileId,
        PatientProfileId = a.PatientProfileId,
        Status = a.Status,
        CreatedAt = a.CreatedAt
    };
}
