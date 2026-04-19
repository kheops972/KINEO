using Kineo.Domain.Enums;

namespace Kineo.Application.DTOs.Auth;

public sealed class RegisterRequest
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public UserRole Role { get; set; }
    public string DisplayName { get; set; } = string.Empty;
}
