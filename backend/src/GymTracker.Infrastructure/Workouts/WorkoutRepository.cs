using GymTracker.Application.Workouts.Interfaces;
using GymTracker.Domain.Workouts;
using GymTracker.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace GymTracker.Infrastructure.Workouts;

public sealed class WorkoutRepository(
    ApplicationDbContext dbContext)
    : IWorkoutRepository
{
    public async Task<IReadOnlyList<Workout>> GetAllAsync(
        Guid userId,
        DateTimeOffset? from,
        DateTimeOffset? to,
        WorkoutType? type,
        CancellationToken cancellationToken = default)
    {
        IQueryable<Workout> query =
            dbContext.Workouts
                .AsNoTracking()
                .Where(workout =>
                    workout.UserId == userId);

        if (from.HasValue)
        {
            query = query.Where(workout =>
                workout.PerformedAt >= from.Value);
        }

        if (to.HasValue)
        {
            query = query.Where(workout =>
                workout.PerformedAt < to.Value);
        }

        if (type.HasValue)
        {
            query = query.Where(workout =>
                workout.Type == type.Value);
        }

        return await query
            .OrderByDescending(workout =>
                workout.PerformedAt)
            .ThenByDescending(workout =>
                workout.Id)
            .ToListAsync(cancellationToken);
    }

    public Task<Workout?> GetByIdAsync(
        Guid workoutId,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        return dbContext.Workouts
            .AsNoTracking()
            .SingleOrDefaultAsync(
                workout =>
                    workout.Id == workoutId
                    && workout.UserId == userId,
                cancellationToken);
    }

    public Task<Workout?> GetForUpdateAsync(
        Guid workoutId,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        return dbContext.Workouts
            .SingleOrDefaultAsync(
                workout =>
                    workout.Id == workoutId
                    && workout.UserId == userId,
                cancellationToken);
    }

    public void Add(Workout workout)
    {
        dbContext.Workouts.Add(workout);
    }

    public void Remove(Workout workout)
    {
        dbContext.Workouts.Remove(workout);
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await dbContext.SaveChangesAsync(
            cancellationToken);
    }
}
