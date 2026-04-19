using Kineo.Domain.Entities;

namespace Kineo.Application.Abstractions;

public interface IJwtTokenService
{
    string CreateAccessToken(User user, CancellationToken cancellationToken = default);
}
