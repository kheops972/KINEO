using Kineo.Domain.Entities;
using Kineo.Infrastructure.Persistence.Configurations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Kineo.Infrastructure.Persistence.Migrations;

[DbContext(typeof(ApplicationDbContext))]
public partial class ApplicationDbContextModelSnapshot : ModelSnapshot
{
    protected override void BuildModel(ModelBuilder modelBuilder)
    {
#pragma warning disable 612, 618
        modelBuilder
            .HasAnnotation("ProductVersion", "9.0.3")
            .HasAnnotation("Relational:MaxIdentifierLength", 63);

        new UserConfiguration().Configure(modelBuilder.Entity<User>());
        new PractitionerProfileConfiguration().Configure(modelBuilder.Entity<PractitionerProfile>());
        new PatientProfileConfiguration().Configure(modelBuilder.Entity<PatientProfile>());
        new AvailabilitySlotConfiguration().Configure(modelBuilder.Entity<AvailabilitySlot>());
        new AppointmentConfiguration().Configure(modelBuilder.Entity<Appointment>());
        new ExerciseTemplateConfiguration().Configure(modelBuilder.Entity<ExerciseTemplate>());
        new ExerciseReminderConfiguration().Configure(modelBuilder.Entity<ExerciseReminder>());
        new NotificationLogConfiguration().Configure(modelBuilder.Entity<NotificationLog>());
        new AiRequestLogConfiguration().Configure(modelBuilder.Entity<AiRequestLog>());
#pragma warning restore 612, 618
    }
}
