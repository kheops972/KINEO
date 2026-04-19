using Kineo.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Kineo.Application.Abstractions;

public interface IApplicationDbContext
{
    DbSet<User> Users { get; }
    DbSet<PractitionerProfile> PractitionerProfiles { get; }
    DbSet<PatientProfile> PatientProfiles { get; }
    DbSet<AvailabilitySlot> AvailabilitySlots { get; }
    DbSet<Appointment> Appointments { get; }
    DbSet<ExerciseTemplate> ExerciseTemplates { get; }
    DbSet<ExerciseReminder> ExerciseReminders { get; }
    DbSet<NotificationLog> NotificationLogs { get; }
    DbSet<AiRequestLog> AiRequestLogs { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
