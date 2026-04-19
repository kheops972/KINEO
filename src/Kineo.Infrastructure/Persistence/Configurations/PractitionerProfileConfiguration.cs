using Kineo.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kineo.Infrastructure.Persistence.Configurations;

public sealed class PractitionerProfileConfiguration : IEntityTypeConfiguration<PractitionerProfile>
{
    public void Configure(EntityTypeBuilder<PractitionerProfile> builder)
    {
        builder.ToTable("practitioner_profiles");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.DisplayName).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Bio).HasMaxLength(4000);
        builder.Property(x => x.LicenseNumber).HasMaxLength(100);

        builder.HasIndex(x => x.UserId).IsUnique();
    }
}
