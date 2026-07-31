namespace GymTracker.Domain.Workouts;

public sealed class Workout
{
    private Workout()
    {
    }

    public Workout(
        Guid userId,
        WorkoutType type,
        int durationMinutes,
        int caloriesBurned,
        int difficulty,
        int fatigue,
        DateTimeOffset performedAt,
        string? notes,
        DateTimeOffset createdAtUtc)
    {
        Id = Guid.NewGuid();
        UserId = userId;
        Type = type;
        DurationMinutes = durationMinutes;
        CaloriesBurned = caloriesBurned;
        Difficulty = difficulty;
        Fatigue = fatigue;
        PerformedAt = performedAt.ToUniversalTime();
        Notes = NormalizeNotes(notes);
        CreatedAtUtc = createdAtUtc.ToUniversalTime();
    }

    public Guid Id { get; private set; }

    public Guid UserId { get; private set; }

    public WorkoutType Type { get; private set; }

    public int DurationMinutes { get; private set; }

    public int CaloriesBurned { get; private set; }

    public int Difficulty { get; private set; }

    public int Fatigue { get; private set; }

    public DateTimeOffset PerformedAt { get; private set; }

    public string? Notes { get; private set; }

    public DateTimeOffset CreatedAtUtc { get; private set; }

    public DateTimeOffset? UpdatedAtUtc { get; private set; }

    public void Update(
        WorkoutType type,
        int durationMinutes,
        int caloriesBurned,
        int difficulty,
        int fatigue,
        DateTimeOffset performedAt,
        string? notes,
        DateTimeOffset updatedAtUtc)
    {
        Type = type;
        DurationMinutes = durationMinutes;
        CaloriesBurned = caloriesBurned;
        Difficulty = difficulty;
        Fatigue = fatigue;
        PerformedAt = performedAt.ToUniversalTime();
        Notes = NormalizeNotes(notes);
        UpdatedAtUtc = updatedAtUtc.ToUniversalTime();
    }

    private static string? NormalizeNotes(string? notes)
    {
        string? normalizedNotes = notes?.Trim();

        return string.IsNullOrWhiteSpace(normalizedNotes)
            ? null
            : normalizedNotes;
    }
}
