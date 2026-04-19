using FluentValidation.TestHelper;
using Kineo.Application.DTOs.Auth;
using Kineo.Application.Validators;
using Kineo.Domain.Enums;
using Xunit;

namespace Kineo.Tests.Validators;

public sealed class RegisterRequestValidatorTests
{
    private readonly RegisterRequestValidator _sut = new();

    [Fact]
    public void Should_have_error_when_email_is_invalid()
    {
        var model = new RegisterRequest
        {
            Email = "not-an-email",
            Password = "longenough",
            DisplayName = "Test User",
            Role = UserRole.Patient
        };

        var result = _sut.TestValidate(model);
        result.ShouldHaveValidationErrorFor(x => x.Email);
    }

    [Fact]
    public void Should_not_have_error_when_model_is_valid()
    {
        var model = new RegisterRequest
        {
            Email = "patient@example.com",
            Password = "longenough",
            DisplayName = "Test User",
            Role = UserRole.Patient
        };

        var result = _sut.TestValidate(model);
        result.ShouldNotHaveAnyValidationErrors();
    }
}
