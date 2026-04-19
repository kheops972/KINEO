using Kineo.Domain.Common;
using Kineo.Domain.Enums;

namespace Kineo.Domain.Entities;

public class User : EntityBase
{
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public UserRole Role { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    public PractitionerProfile? PractitionerProfile { get; set; }
    public PatientProfile? PatientProfile { get; set; }
}
