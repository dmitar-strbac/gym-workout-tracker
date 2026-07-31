namespace GymTracker.Application.Progress.Contracts;

public sealed record WeeklyProgressResponse(
    int WeekNumber,
    DateOnly StartDate,
    DateOnly EndDate,
    int TotalDurationMinutes,
    int WorkoutCount,
    decimal? AverageDifficulty,
    decimal? AverageFatigue);
