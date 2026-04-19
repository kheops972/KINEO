using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Kineo.Infrastructure.Persistence.Migrations;

[Migration("20260419120000_InitialCreate")]
public partial class InitialCreate : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "users",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Email = table.Column<string>(type: "character varying(320)", maxLength: 320, nullable: false),
                PasswordHash = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                Role = table.Column<int>(type: "integer", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table => table.PrimaryKey("PK_users", x => x.Id));

        migrationBuilder.CreateTable(
            name: "practitioner_profiles",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                UserId = table.Column<Guid>(type: "uuid", nullable: false),
                DisplayName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                Bio = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: true),
                LicenseNumber = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_practitioner_profiles", x => x.Id);
                table.ForeignKey(
                    name: "FK_practitioner_profiles_users_UserId",
                    column: x => x.UserId,
                    principalTable: "users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "patient_profiles",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                UserId = table.Column<Guid>(type: "uuid", nullable: false),
                DisplayName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                DateOfBirth = table.Column<DateOnly>(type: "date", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_patient_profiles", x => x.Id);
                table.ForeignKey(
                    name: "FK_patient_profiles_users_UserId",
                    column: x => x.UserId,
                    principalTable: "users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "availability_slots",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                PractitionerProfileId = table.Column<Guid>(type: "uuid", nullable: false),
                StartUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                EndUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                IsBooked = table.Column<bool>(type: "boolean", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_availability_slots", x => x.Id);
                table.ForeignKey(
                    name: "FK_availability_slots_practitioner_profiles_PractitionerProfileId",
                    column: x => x.PractitionerProfileId,
                    principalTable: "practitioner_profiles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "exercise_templates",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                PractitionerProfileId = table.Column<Guid>(type: "uuid", nullable: false),
                Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                Description = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: true),
                Instructions = table.Column<string>(type: "character varying(8000)", maxLength: 8000, nullable: true),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_exercise_templates", x => x.Id);
                table.ForeignKey(
                    name: "FK_exercise_templates_practitioner_profiles_PractitionerProfileId",
                    column: x => x.PractitionerProfileId,
                    principalTable: "practitioner_profiles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "appointments",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                AvailabilitySlotId = table.Column<Guid>(type: "uuid", nullable: false),
                PractitionerProfileId = table.Column<Guid>(type: "uuid", nullable: false),
                PatientProfileId = table.Column<Guid>(type: "uuid", nullable: false),
                Status = table.Column<int>(type: "integer", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_appointments", x => x.Id);
                table.ForeignKey(
                    name: "FK_appointments_availability_slots_AvailabilitySlotId",
                    column: x => x.AvailabilitySlotId,
                    principalTable: "availability_slots",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_appointments_patient_profiles_PatientProfileId",
                    column: x => x.PatientProfileId,
                    principalTable: "patient_profiles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_appointments_practitioner_profiles_PractitionerProfileId",
                    column: x => x.PractitionerProfileId,
                    principalTable: "practitioner_profiles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "exercise_reminders",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                PatientProfileId = table.Column<Guid>(type: "uuid", nullable: false),
                ExerciseTemplateId = table.Column<Guid>(type: "uuid", nullable: false),
                ScheduledUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                IsCompleted = table.Column<bool>(type: "boolean", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_exercise_reminders", x => x.Id);
                table.ForeignKey(
                    name: "FK_exercise_reminders_exercise_templates_ExerciseTemplateId",
                    column: x => x.ExerciseTemplateId,
                    principalTable: "exercise_templates",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_exercise_reminders_patient_profiles_PatientProfileId",
                    column: x => x.PatientProfileId,
                    principalTable: "patient_profiles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "notification_logs",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                UserId = table.Column<Guid>(type: "uuid", nullable: false),
                Channel = table.Column<int>(type: "integer", nullable: false),
                Payload = table.Column<string>(type: "character varying(8000)", maxLength: 8000, nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_notification_logs", x => x.Id);
                table.ForeignKey(
                    name: "FK_notification_logs_users_UserId",
                    column: x => x.UserId,
                    principalTable: "users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "ai_request_logs",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                UserId = table.Column<Guid>(type: "uuid", nullable: true),
                Operation = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                Model = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                PromptTokens = table.Column<int>(type: "integer", nullable: true),
                CompletionTokens = table.Column<int>(type: "integer", nullable: true),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ai_request_logs", x => x.Id);
                table.ForeignKey(
                    name: "FK_ai_request_logs_users_UserId",
                    column: x => x.UserId,
                    principalTable: "users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.SetNull);
            });

        migrationBuilder.CreateIndex(
            name: "IX_ai_request_logs_CreatedAt",
            table: "ai_request_logs",
            column: "CreatedAt");

        migrationBuilder.CreateIndex(
            name: "IX_appointments_AvailabilitySlotId",
            table: "appointments",
            column: "AvailabilitySlotId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_appointments_PatientProfileId",
            table: "appointments",
            column: "PatientProfileId");

        migrationBuilder.CreateIndex(
            name: "IX_appointments_PractitionerProfileId",
            table: "appointments",
            column: "PractitionerProfileId");

        migrationBuilder.CreateIndex(
            name: "IX_availability_slots_PractitionerProfileId_StartUtc",
            table: "availability_slots",
            columns: new[] { "PractitionerProfileId", "StartUtc" });

        migrationBuilder.CreateIndex(
            name: "IX_exercise_reminders_PatientProfileId_ScheduledUtc",
            table: "exercise_reminders",
            columns: new[] { "PatientProfileId", "ScheduledUtc" });

        migrationBuilder.CreateIndex(
            name: "IX_notification_logs_UserId_CreatedAt",
            table: "notification_logs",
            columns: new[] { "UserId", "CreatedAt" });

        migrationBuilder.CreateIndex(
            name: "IX_patient_profiles_UserId",
            table: "patient_profiles",
            column: "UserId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_practitioner_profiles_UserId",
            table: "practitioner_profiles",
            column: "UserId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_users_Email",
            table: "users",
            column: "Email",
            unique: true);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "ai_request_logs");
        migrationBuilder.DropTable(name: "notification_logs");
        migrationBuilder.DropTable(name: "exercise_reminders");
        migrationBuilder.DropTable(name: "appointments");
        migrationBuilder.DropTable(name: "availability_slots");
        migrationBuilder.DropTable(name: "exercise_templates");
        migrationBuilder.DropTable(name: "patient_profiles");
        migrationBuilder.DropTable(name: "practitioner_profiles");
        migrationBuilder.DropTable(name: "users");
    }
}
