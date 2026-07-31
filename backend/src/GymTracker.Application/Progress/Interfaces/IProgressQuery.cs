using GymTracker.Application.Progress.Models;

namespace GymTracker.Application.Progress.Interfaces;

public interface IProgressQuery
{
    Task<IReadOnlyList<WorkoutProgressData>> GetMonthlyDataAsync(
        Guid userId,
        DateTimeOffset monthStartUtc,
        DateTimeOffset nextMonthStartUtc,
        CancellationToken cancellationToken = default);
}
