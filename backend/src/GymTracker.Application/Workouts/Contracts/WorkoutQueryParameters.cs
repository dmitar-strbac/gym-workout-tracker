using GymTracker.Domain.Workouts;

namespace GymTracker.Application.Workouts.Contracts;

public sealed class WorkoutQueryParameters
{
    public DateTimeOffset? From { get; init; }

    public DateTimeOffset? To { get; init; }

    public WorkoutType? Type { get; init; }
}
