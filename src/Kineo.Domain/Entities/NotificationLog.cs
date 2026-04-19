using Kineo.Domain.Common;
using Kineo.Domain.Enums;

namespace Kineo.Domain.Entities;

public class NotificationLog : EntityBase
{
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    public NotificationChannel Channel { get; set; }
    public string Payload { get; set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}
