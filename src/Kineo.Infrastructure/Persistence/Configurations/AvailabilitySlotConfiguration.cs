using Kineo.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kineo.Infrastructure.Persistence.Configurations;

public sealed class AvailabilitySlotConfiguration : IEntityTypeConfiguration<AvailabilitySlot>
{
    public void Configure(EntityTypeBuilder<AvailabilitySlot> builder)
    {
        builder.ToTable("availability_slots");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.StartUtc).IsRequired();
        builder.Property(x => x.EndUtc).IsRequired();
        builder.Property(x => x.IsBooked).IsRequired();

        builder.HasIndex(x => new { x.PractitionerProfileId, x.StartUtc });

        builder.HasOne(x => x.PractitionerProfile)
            .WithMany(x => x.AvailabilitySlots)
            .HasForeignKey(x => x.PractitionerProfileId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
