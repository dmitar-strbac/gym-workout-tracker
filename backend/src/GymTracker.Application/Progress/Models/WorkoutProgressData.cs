namespace GymTracker.Application.Progress.Models;

public sealed record WorkoutProgressData(
    DateTimeOffset PerformedAt,
    int DurationMinutes,
    int Difficulty,
    int Fatigue);
