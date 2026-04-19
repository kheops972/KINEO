using Kineo.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kineo.Infrastructure.Persistence.Configurations;

public sealed class ExerciseReminderConfiguration : IEntityTypeConfiguration<ExerciseReminder>
{
    public void Configure(EntityTypeBuilder<ExerciseReminder> builder)
    {
        builder.ToTable("exercise_reminders");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.ScheduledUtc).IsRequired();
        builder.Property(x => x.IsCompleted).IsRequired();

        builder.HasIndex(x => new { x.PatientProfileId, x.ScheduledUtc });

        builder.HasOne(x => x.PatientProfile)
            .WithMany(x => x.ExerciseReminders)
            .HasForeignKey(x => x.PatientProfileId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.ExerciseTemplate)
            .WithMany(x => x.ExerciseReminders)
            .HasForeignKey(x => x.ExerciseTemplateId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
