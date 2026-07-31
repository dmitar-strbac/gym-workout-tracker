using GymTracker.Application.Common.Exceptions;
using GymTracker.Application.Workouts.Contracts;
using GymTracker.Application.Workouts.Interfaces;
using GymTracker.Domain.Workouts;

namespace GymTracker.Application.Workouts.Services;

public sealed class WorkoutService(
    IWorkoutRepository workoutRepository,
    TimeProvider timeProvider)
    : IWorkoutService
{
    public async Task<WorkoutResponse> CreateAsync(
        Guid userId,
        CreateWorkoutRequest request,
        CancellationToken cancellationToken = default)
    {
        DateTimeOffset nowUtc = timeProvider.GetUtcNow();

        ValidateWorkout(
            request.Type,
            request.DurationMinutes,
            request.CaloriesBurned,
            request.Difficulty,
            request.Fatigue,
            request.PerformedAt,
            request.Notes,
            nowUtc);

        var workout = new Workout(
            userId,
            request.Type,
            request.DurationMinutes,
            request.CaloriesBurned,
            request.Difficulty,
            request.Fatigue,
            request.PerformedAt.ToUniversalTime(),
            request.Notes,
            nowUtc);

        workoutRepository.Add(workout);

        await workoutRepository.SaveChangesAsync(
            cancellationToken);

        return MapWorkout(workout);
    }

    public async Task<IReadOnlyList<WorkoutResponse>> GetAllAsync(
        Guid userId,
        WorkoutQueryParameters query,
        CancellationToken cancellationToken = default)
    {
        ValidateQuery(query);

        DateTimeOffset? fromUtc =
            query.From?.ToUniversalTime();

        DateTimeOffset? toUtc =
            query.To?.ToUniversalTime();

        IReadOnlyList<Workout> workouts =
            await workoutRepository.GetAllAsync(
                userId,
                fromUtc,
                toUtc,
                query.Type,
                cancellationToken);

        return workouts
            .Select(MapWorkout)
            .ToArray();
    }

    public async Task<WorkoutResponse> GetByIdAsync(
        Guid userId,
        Guid workoutId,
        CancellationToken cancellationToken = default)
    {
        Workout workout =
            await workoutRepository.GetByIdAsync(
                workoutId,
                userId,
                cancellationToken)
            ?? throw new NotFoundException(
                "The requested workout could not be found.");

        return MapWorkout(workout);
    }

    public async Task<WorkoutResponse> UpdateAsync(
        Guid userId,
        Guid workoutId,
        UpdateWorkoutRequest request,
        CancellationToken cancellationToken = default)
    {
        Workout workout =
            await workoutRepository.GetForUpdateAsync(
                workoutId,
                userId,
                cancellationToken)
            ?? throw new NotFoundException(
                "The requested workout could not be found.");

        DateTimeOffset nowUtc = timeProvider.GetUtcNow();

        ValidateWorkout(
            request.Type,
            request.DurationMinutes,
            request.CaloriesBurned,
            request.Difficulty,
            request.Fatigue,
            request.PerformedAt,
            request.Notes,
            nowUtc);

        workout.Update(
            request.Type,
            request.DurationMinutes,
            request.CaloriesBurned,
            request.Difficulty,
            request.Fatigue,
            request.PerformedAt.ToUniversalTime(),
            request.Notes,
            nowUtc);

        await workoutRepository.SaveChangesAsync(
            cancellationToken);

        return MapWorkout(workout);
    }

    public async Task DeleteAsync(
        Guid userId,
        Guid workoutId,
        CancellationToken cancellationToken = default)
    {
        Workout workout =
            await workoutRepository.GetForUpdateAsync(
                workoutId,
                userId,
                cancellationToken)
            ?? throw new NotFoundException(
                "The requested workout could not be found.");

        workoutRepository.Remove(workout);

        await workoutRepository.SaveChangesAsync(
            cancellationToken);
    }

    private static void ValidateWorkout(
        WorkoutType type,
        int durationMinutes,
        int caloriesBurned,
        int difficulty,
        int fatigue,
        DateTimeOffset performedAt,
        string? notes,
        DateTimeOffset nowUtc)
    {
        var errors = new List<string>();

        if (!Enum.IsDefined(type))
        {
            errors.Add(
                "Workout type must be a supported value.");
        }

        if (durationMinutes is < 1 or > 1440)
        {
            errors.Add(
                "Duration must be between 1 and 1440 minutes.");
        }

        if (caloriesBurned is < 0 or > 10000)
        {
            errors.Add(
                "Calories burned must be between 0 and 10000.");
        }

        if (difficulty is < 1 or > 10)
        {
            errors.Add(
                "Difficulty must be between 1 and 10.");
        }

        if (fatigue is < 1 or > 10)
        {
            errors.Add(
                "Fatigue must be between 1 and 10.");
        }

        if (performedAt.ToUniversalTime() > nowUtc)
        {
            errors.Add(
                "Workout date and time cannot be in the future.");
        }

        if (notes?.Length > 1000)
        {
            errors.Add(
                "Notes cannot exceed 1000 characters.");
        }

        if (errors.Count > 0)
        {
            throw new RequestValidationException(
                "The workout data is invalid.",
                errors);
        }
    }

    private static void ValidateQuery(
        WorkoutQueryParameters query)
    {
        var errors = new List<string>();

        if (query.Type.HasValue
            && !Enum.IsDefined(query.Type.Value))
        {
            errors.Add(
                "Workout type must be a supported value.");
        }

        if (query.From.HasValue
            && query.To.HasValue
            && query.From.Value >= query.To.Value)
        {
            errors.Add(
                "The 'from' date must be earlier than the 'to' date.");
        }

        if (errors.Count > 0)
        {
            throw new RequestValidationException(
                "The workout query is invalid.",
                errors);
        }
    }

    private static WorkoutResponse MapWorkout(
        Workout workout)
    {
        return new WorkoutResponse(
            workout.Id,
            workout.Type,
            workout.DurationMinutes,
            workout.CaloriesBurned,
            workout.Difficulty,
            workout.Fatigue,
            workout.PerformedAt,
            workout.Notes,
            workout.CreatedAtUtc,
            workout.UpdatedAtUtc);
    }
}
