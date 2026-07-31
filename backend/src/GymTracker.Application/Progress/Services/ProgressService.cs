using GymTracker.Application.Common.Exceptions;
using GymTracker.Application.Progress.Contracts;
using GymTracker.Application.Progress.Interfaces;
using GymTracker.Application.Progress.Models;

namespace GymTracker.Application.Progress.Services;

public sealed class ProgressService(
    IProgressQuery progressQuery)
    : IProgressService
{
    public async Task<MonthlyProgressResponse> GetMonthlyAsync(
        Guid userId,
        MonthlyProgressQuery query,
        CancellationToken cancellationToken = default)
    {
        ValidateQuery(query);

        var monthStart = new DateOnly(
            query.Year,
            query.Month,
            1);

        DateOnly nextMonthStart =
            monthStart.AddMonths(1);

        DateOnly monthEnd =
            nextMonthStart.AddDays(-1);

        var monthStartUtc = new DateTimeOffset(
            monthStart.ToDateTime(
                TimeOnly.MinValue,
                DateTimeKind.Utc));

        var nextMonthStartUtc = new DateTimeOffset(
            nextMonthStart.ToDateTime(
                TimeOnly.MinValue,
                DateTimeKind.Utc));

        IReadOnlyList<WorkoutProgressData> workouts =
            await progressQuery.GetMonthlyDataAsync(
                userId,
                monthStartUtc,
                nextMonthStartUtc,
                cancellationToken);

        IReadOnlyDictionary<DateOnly, WorkoutProgressData[]> workoutsByWeek =
            workouts
                .GroupBy(workout =>
                    GetWeekStart(
                        DateOnly.FromDateTime(
                            workout.PerformedAt.UtcDateTime)))
                .ToDictionary(
                    group => group.Key,
                    group => group.ToArray());

        var weeks = new List<WeeklyProgressResponse>();

        DateOnly calendarWeekStart =
            GetWeekStart(monthStart);

        int weekNumber = 1;

        while (calendarWeekStart <= monthEnd)
        {
            DateOnly calendarWeekEnd =
                calendarWeekStart.AddDays(6);

            DateOnly responseStartDate =
                calendarWeekStart < monthStart
                    ? monthStart
                    : calendarWeekStart;

            DateOnly responseEndDate =
                calendarWeekEnd > monthEnd
                    ? monthEnd
                    : calendarWeekEnd;

            workoutsByWeek.TryGetValue(
                calendarWeekStart,
                out WorkoutProgressData[]? weeklyWorkouts);

            weeks.Add(
                CreateWeeklyResponse(
                    weekNumber,
                    responseStartDate,
                    responseEndDate,
                    weeklyWorkouts
                        ?? Array.Empty<WorkoutProgressData>()));

            calendarWeekStart =
                calendarWeekStart.AddDays(7);

            weekNumber++;
        }

        return new MonthlyProgressResponse(
            query.Year,
            query.Month,
            weeks);
    }

    private static WeeklyProgressResponse CreateWeeklyResponse(
        int weekNumber,
        DateOnly startDate,
        DateOnly endDate,
        IReadOnlyCollection<WorkoutProgressData> workouts)
    {
        if (workouts.Count == 0)
        {
            return new WeeklyProgressResponse(
                weekNumber,
                startDate,
                endDate,
                TotalDurationMinutes: 0,
                WorkoutCount: 0,
                AverageDifficulty: null,
                AverageFatigue: null);
        }

        int totalDurationMinutes =
            workouts.Sum(workout =>
                workout.DurationMinutes);

        decimal averageDifficulty =
            Math.Round(
                workouts.Average(workout =>
                    (decimal)workout.Difficulty),
                2,
                MidpointRounding.AwayFromZero);

        decimal averageFatigue =
            Math.Round(
                workouts.Average(workout =>
                    (decimal)workout.Fatigue),
                2,
                MidpointRounding.AwayFromZero);

        return new WeeklyProgressResponse(
            weekNumber,
            startDate,
            endDate,
            totalDurationMinutes,
            workouts.Count,
            averageDifficulty,
            averageFatigue);
    }

    private static DateOnly GetWeekStart(
        DateOnly date)
    {
        int daysSinceMonday =
            ((int)date.DayOfWeek
                - (int)DayOfWeek.Monday
                + 7)
            % 7;

        return date.AddDays(-daysSinceMonday);
    }

    private static void ValidateQuery(
        MonthlyProgressQuery query)
    {
        var errors = new List<string>();

        if (query.Year is < 1 or > 9998)
        {
            errors.Add(
                "Year must be between 1 and 9998.");
        }

        if (query.Month is < 1 or > 12)
        {
            errors.Add(
                "Month must be between 1 and 12.");
        }

        if (errors.Count > 0)
        {
            throw new RequestValidationException(
                "The progress query is invalid.",
                errors);
        }
    }
}
