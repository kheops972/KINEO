using Kineo.Application.Abstractions;
using Kineo.Application.Common;
using Kineo.Application.DTOs.Auth;
using Kineo.Application.Options;
using Kineo.Domain.Entities;
using Kineo.Domain.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Kineo.Application.Services;

public sealed class AuthService : IAuthService
{
    private readonly IApplicationDbContext _db;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly IPasswordHasher<User> _passwordHasher;
    private readonly JwtOptions _jwtOptions;
    private readonly IDateTimeProvider _clock;

    public AuthService(
        IApplicationDbContext db,
        IJwtTokenService jwtTokenService,
        IPasswordHasher<User> passwordHasher,
        IOptions<JwtOptions> jwtOptions,
        IDateTimeProvider clock)
    {
        _db = db;
        _jwtTokenService = jwtTokenService;
        _passwordHasher = passwordHasher;
        _jwtOptions = jwtOptions.Value;
        _clock = clock;
    }

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        if (await _db.Users.AnyAsync(u => u.Email == email, cancellationToken))
        {
            throw new InvalidOperationException("Email is already registered.");
        }

        if (request.Role is not (UserRole.Practitioner or UserRole.Patient))
        {
            throw new InvalidOperationException("Unsupported role.");
        }

        var user = new User
        {
            Email = email,
            PasswordHash = string.Empty,
            Role = request.Role
        };

        user.PasswordHash = _passwordHasher.HashPassword(user, request.Password);

        if (request.Role == UserRole.Practitioner)
        {
            user.PractitionerProfile = new PractitionerProfile { DisplayName = request.DisplayName };
        }
        else
        {
            user.PatientProfile = new PatientProfile { DisplayName = request.DisplayName };
        }

        _db.Users.Add(user);
        await _db.SaveChangesAsync(cancellationToken);

        return CreateAuthResponse(user);
    }

    public async Task<AuthResponse?> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var user = await _db.Users.SingleOrDefaultAsync(u => u.Email == email, cancellationToken);
        if (user is null)
        {
            return null;
        }

        var verification = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
        if (verification == PasswordVerificationResult.Failed)
        {
            return null;
        }

        if (verification == PasswordVerificationResult.SuccessRehashNeeded)
        {
            user.PasswordHash = _passwordHasher.HashPassword(user, request.Password);
            await _db.SaveChangesAsync(cancellationToken);
        }

        return CreateAuthResponse(user);
    }

    private AuthResponse CreateAuthResponse(User user)
    {
        var expires = _clock.UtcNow.AddMinutes(_jwtOptions.AccessTokenMinutes);
        var token = _jwtTokenService.CreateAccessToken(user);
        return new AuthResponse
        {
            AccessToken = token,
            ExpiresAtUtc = expires,
            UserId = user.Id,
            Email = user.Email,
            Role = UserRoleMapper.ToRoleName(user.Role)
        };
    }
}
