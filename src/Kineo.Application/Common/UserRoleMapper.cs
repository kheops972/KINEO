using Kineo.Application.Authorization;
using Kineo.Domain.Enums;

namespace Kineo.Application.Common;

public static class UserRoleMapper
{
    public static string ToRoleName(UserRole role) =>
        role switch
        {
            UserRole.Practitioner => Roles.Practitioner,
            UserRole.Patient => Roles.Patient,
            _ => throw new ArgumentOutOfRangeException(nameof(role), role, null)
        };
}
