using GymTracker.Application.Authentication.Interfaces;
using GymTracker.Application.Authentication.Services;
using GymTracker.Application.Progress.Interfaces;
using GymTracker.Application.Progress.Services;
using GymTracker.Application.Workouts.Interfaces;
using GymTracker.Application.Workouts.Services;
using Microsoft.Extensions.DependencyInjection;

namespace GymTracker.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(
        this IServiceCollection services)
    {
        services.AddScoped<
            IAuthenticationService,
            AuthenticationService>();

        services.AddScoped<
            IWorkoutService,
            WorkoutService>();

        services.AddScoped<
            IProgressService,
            ProgressService>();

        return services;
    }
}
