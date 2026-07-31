using GymTracker.Application.Progress.Interfaces;
using GymTracker.Application.Progress.Models;
using GymTracker.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace GymTracker.Infrastructure.Progress;

public sealed class ProgressQuery(
    ApplicationDbContext dbContext)
    : IProgressQuery
{
    public async Task<IReadOnlyList<WorkoutProgressData>>
        GetMonthlyDataAsync(
            Guid userId,
            DateTimeOffset monthStartUtc,
            DateTimeOffset nextMonthStartUtc,
            CancellationToken cancellationToken = default)
    {
        return await dbContext.Workouts
            .AsNoTracking()
            .Where(workout =>
                workout.UserId == userId
                && workout.PerformedAt >= monthStartUtc
                && workout.PerformedAt < nextMonthStartUtc)
            .Select(workout =>
                new WorkoutProgressData(
                    workout.PerformedAt,
                    workout.DurationMinutes,
                    workout.Difficulty,
                    workout.Fatigue))
            .ToListAsync(cancellationToken);
    }
}
