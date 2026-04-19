using FluentValidation;
using Kineo.Application.Options;
using Kineo.Application.Services;
using Kineo.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace Kineo.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);
        services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();

        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IAppointmentService, AppointmentService>();
        services.AddScoped<IExerciseTemplateService, ExerciseTemplateService>();
        services.AddScoped<IAvailabilitySlotService, AvailabilitySlotService>();

        services.AddOptions<JwtOptions>();

        return services;
    }
}
