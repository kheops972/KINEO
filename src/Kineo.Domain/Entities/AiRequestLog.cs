using Kineo.Domain.Common;

namespace Kineo.Domain.Entities;

public class AiRequestLog : EntityBase
{
    public Guid? UserId { get; set; }
    public User? User { get; set; }
    public string Operation { get; set; } = string.Empty;
    public string? Model { get; set; }
    public int? PromptTokens { get; set; }
    public int? CompletionTokens { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}
