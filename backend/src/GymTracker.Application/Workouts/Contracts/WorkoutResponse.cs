using GymTracker.Domain.Workouts;

namespace GymTracker.Application.Workouts.Contracts;

public sealed record WorkoutResponse(
    Guid Id,
    WorkoutType Type,
    int DurationMinutes,
    int CaloriesBurned,
    int Difficulty,
    int Fatigue,
    DateTimeOffset PerformedAt,
    string? Notes,
    DateTimeOffset CreatedAtUtc,
    DateTimeOffset? UpdatedAtUtc);
