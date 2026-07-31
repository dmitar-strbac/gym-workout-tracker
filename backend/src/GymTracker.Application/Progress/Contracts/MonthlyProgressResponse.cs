namespace GymTracker.Application.Progress.Contracts;

public sealed record MonthlyProgressResponse(
    int Year,
    int Month,
    IReadOnlyList<WeeklyProgressResponse> Weeks);
