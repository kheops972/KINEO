using Kineo.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kineo.Infrastructure.Persistence.Configurations;

public sealed class ExerciseTemplateConfiguration : IEntityTypeConfiguration<ExerciseTemplate>
{
    public void Configure(EntityTypeBuilder<ExerciseTemplate> builder)
    {
        builder.ToTable("exercise_templates");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Description).HasMaxLength(4000);
        builder.Property(x => x.Instructions).HasMaxLength(8000);
        builder.Property(x => x.CreatedAt).IsRequired();

        builder.HasOne(x => x.PractitionerProfile)
            .WithMany(x => x.ExerciseTemplates)
            .HasForeignKey(x => x.PractitionerProfileId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
