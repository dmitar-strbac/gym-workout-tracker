using GymTracker.Application.Workouts.Contracts;

namespace GymTracker.Application.Workouts.Interfaces;

public interface IWorkoutService
{
    Task<WorkoutResponse> CreateAsync(
        Guid userId,
        CreateWorkoutRequest request,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<WorkoutResponse>> GetAllAsync(
        Guid userId,
        WorkoutQueryParameters query,
        CancellationToken cancellationToken = default);

    Task<WorkoutResponse> GetByIdAsync(
        Guid userId,
        Guid workoutId,
        CancellationToken cancellationToken = default);

    Task<WorkoutResponse> UpdateAsync(
        Guid userId,
        Guid workoutId,
        UpdateWorkoutRequest request,
        CancellationToken cancellationToken = default);

    Task DeleteAsync(
        Guid userId,
        Guid workoutId,
        CancellationToken cancellationToken = default);
}
