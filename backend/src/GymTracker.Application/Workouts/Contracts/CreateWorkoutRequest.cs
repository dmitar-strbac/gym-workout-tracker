using System.ComponentModel.DataAnnotations;
using GymTracker.Domain.Workouts;

namespace GymTracker.Application.Workouts.Contracts;

public sealed record CreateWorkoutRequest(
    [EnumDataType(typeof(WorkoutType))]
    WorkoutType Type,

    [Range(1, 1440)]
    int DurationMinutes,

    [Range(0, 10000)]
    int CaloriesBurned,

    [Range(1, 10)]
    int Difficulty,

    [Range(1, 10)]
    int Fatigue,

    DateTimeOffset PerformedAt,

    [StringLength(1000)]
    string? Notes);
