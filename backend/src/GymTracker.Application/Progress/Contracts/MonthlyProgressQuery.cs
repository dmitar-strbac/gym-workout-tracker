namespace GymTracker.Application.Progress.Contracts;

public sealed class MonthlyProgressQuery
{
    public int Year { get; init; }

    public int Month { get; init; }
}
