using GymTracker.Domain.Workouts;

namespace GymTracker.Application.Workouts.Interfaces;

public interface IWorkoutRepository
{
    Task<IReadOnlyList<Workout>> GetAllAsync(
        Guid userId,
        DateTimeOffset? from,
        DateTimeOffset? to,
        WorkoutType? type,
        CancellationToken cancellationToken = default);

    Task<Workout?> GetByIdAsync(
        Guid workoutId,
        Guid userId,
        CancellationToken cancellationToken = default);

    Task<Workout?> GetForUpdateAsync(
        Guid workoutId,
        Guid userId,
        CancellationToken cancellationToken = default);

    void Add(Workout workout);

    void Remove(Workout workout);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}
