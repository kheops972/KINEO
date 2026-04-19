using Kineo.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kineo.Infrastructure.Persistence.Configurations;

public sealed class AppointmentConfiguration : IEntityTypeConfiguration<Appointment>
{
    public void Configure(EntityTypeBuilder<Appointment> builder)
    {
        builder.ToTable("appointments");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Status).HasConversion<int>();
        builder.Property(x => x.CreatedAt).IsRequired();

        builder.HasIndex(x => x.AvailabilitySlotId).IsUnique();

        builder.HasOne(x => x.AvailabilitySlot)
            .WithOne(x => x.Appointment)
            .HasForeignKey<Appointment>(x => x.AvailabilitySlotId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.PractitionerProfile)
            .WithMany(x => x.PractitionerAppointments)
            .HasForeignKey(x => x.PractitionerProfileId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.PatientProfile)
            .WithMany(x => x.PatientAppointments)
            .HasForeignKey(x => x.PatientProfileId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
