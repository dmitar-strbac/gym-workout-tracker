using GymTracker.Application.Common.Exceptions;
using GymTracker.Application.Progress.Contracts;
using GymTracker.Application.Progress.Interfaces;
using GymTracker.Application.Progress.Models;
using GymTracker.Application.Progress.Services;
using NSubstitute;

namespace GymTracker.UnitTests.Progress;

public sealed class ProgressServiceTests
{
    private readonly IProgressQuery progressQuery;
    private readonly ProgressService progressService;

    public ProgressServiceTests()
    {
        progressQuery =
            Substitute.For<IProgressQuery>();

        progressService =
            new ProgressService(progressQuery);
    }

    [Fact]
    public async Task GetMonthlyAsync_WithWorkoutsInMultipleWeeks_ReturnsWeeklyStatistics()
    {
        // Arrange
        Guid userId = Guid.NewGuid();

        var query = new MonthlyProgressQuery
        {
            Year = 2026,
            Month = 7,
        };

        IReadOnlyList<WorkoutProgressData> workouts =
        [
            new(
                new DateTimeOffset(
                    2026,
                    7,
                    1,
                    10,
                    0,
                    0,
                    TimeSpan.Zero),
                60,
                8,
                7),

            new(
                new DateTimeOffset(
                    2026,
                    7,
                    5,
                    18,
                    0,
                    0,
                    TimeSpan.Zero),
                30,
                6,
                5),

            new(
                new DateTimeOffset(
                    2026,
                    7,
                    13,
                    12,
                    0,
                    0,
                    TimeSpan.Zero),
                90,
                9,
                8),

            new(
                new DateTimeOffset(
                    2026,
                    7,
                    15,
                    17,
                    0,
                    0,
                    TimeSpan.Zero),
                45,
                7,
                6),
        ];

        DateTimeOffset monthStartUtc =
            new(
                2026,
                7,
                1,
                0,
                0,
                0,
                TimeSpan.Zero);

        DateTimeOffset nextMonthStartUtc =
            new(
                2026,
                8,
                1,
                0,
                0,
                0,
                TimeSpan.Zero);

        progressQuery
            .GetMonthlyDataAsync(
                userId,
                monthStartUtc,
                nextMonthStartUtc,
                Arg.Any<CancellationToken>())
            .Returns(workouts);

        // Act
        MonthlyProgressResponse response =
            await progressService.GetMonthlyAsync(
                userId,
                query);

        // Assert
        Assert.Equal(2026, response.Year);
        Assert.Equal(7, response.Month);
        Assert.Equal(5, response.Weeks.Count);

        WeeklyProgressResponse firstWeek =
            response.Weeks[0];

        Assert.Equal(1, firstWeek.WeekNumber);
        Assert.Equal(
            new DateOnly(2026, 7, 1),
            firstWeek.StartDate);

        Assert.Equal(
            new DateOnly(2026, 7, 5),
            firstWeek.EndDate);

        Assert.Equal(
            90,
            firstWeek.TotalDurationMinutes);

        Assert.Equal(
            2,
            firstWeek.WorkoutCount);

        Assert.Equal(
            7m,
            firstWeek.AverageDifficulty);

        Assert.Equal(
            6m,
            firstWeek.AverageFatigue);

        WeeklyProgressResponse secondWeek =
            response.Weeks[1];

        Assert.Equal(2, secondWeek.WeekNumber);
        Assert.Equal(
            new DateOnly(2026, 7, 6),
            secondWeek.StartDate);

        Assert.Equal(
            new DateOnly(2026, 7, 12),
            secondWeek.EndDate);

        Assert.Equal(
            0,
            secondWeek.TotalDurationMinutes);

        Assert.Equal(
            0,
            secondWeek.WorkoutCount);

        Assert.Null(
            secondWeek.AverageDifficulty);

        Assert.Null(
            secondWeek.AverageFatigue);

        WeeklyProgressResponse thirdWeek =
            response.Weeks[2];

        Assert.Equal(
            135,
            thirdWeek.TotalDurationMinutes);

        Assert.Equal(
            2,
            thirdWeek.WorkoutCount);

        Assert.Equal(
            8m,
            thirdWeek.AverageDifficulty);

        Assert.Equal(
            7m,
            thirdWeek.AverageFatigue);

        await progressQuery.Received(1)
            .GetMonthlyDataAsync(
                userId,
                monthStartUtc,
                nextMonthStartUtc,
                Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task GetMonthlyAsync_WithoutWorkouts_ReturnsAllWeeksWithZeroStatistics()
    {
        // Arrange
        Guid userId = Guid.NewGuid();

        var query = new MonthlyProgressQuery
        {
            Year = 2026,
            Month = 2,
        };

        progressQuery
            .GetMonthlyDataAsync(
                userId,
                new DateTimeOffset(
                    2026,
                    2,
                    1,
                    0,
                    0,
                    0,
                    TimeSpan.Zero),
                new DateTimeOffset(
                    2026,
                    3,
                    1,
                    0,
                    0,
                    0,
                    TimeSpan.Zero),
                Arg.Any<CancellationToken>())
            .Returns(
                Array.Empty<WorkoutProgressData>());

        // Act
        MonthlyProgressResponse response =
            await progressService.GetMonthlyAsync(
                userId,
                query);

        // Assert
        Assert.Equal(5, response.Weeks.Count);

        Assert.All(
            response.Weeks,
            week =>
            {
                Assert.Equal(
                    0,
                    week.TotalDurationMinutes);

                Assert.Equal(
                    0,
                    week.WorkoutCount);

                Assert.Null(
                    week.AverageDifficulty);

                Assert.Null(
                    week.AverageFatigue);
            });

        Assert.Equal(
            new DateOnly(2026, 2, 1),
            response.Weeks[0].StartDate);

        Assert.Equal(
            new DateOnly(2026, 2, 1),
            response.Weeks[0].EndDate);

        Assert.Equal(
            new DateOnly(2026, 2, 23),
            response.Weeks[^1].StartDate);

        Assert.Equal(
            new DateOnly(2026, 2, 28),
            response.Weeks[^1].EndDate);
    }

    [Fact]
    public async Task GetMonthlyAsync_WithDecimalAverages_RoundsToTwoDecimalPlaces()
    {
        // Arrange
        Guid userId = Guid.NewGuid();

        var query = new MonthlyProgressQuery
        {
            Year = 2026,
            Month = 7,
        };

        IReadOnlyList<WorkoutProgressData> workouts =
        [
            new(
                new DateTimeOffset(
                    2026,
                    7,
                    7,
                    10,
                    0,
                    0,
                    TimeSpan.Zero),
                30,
                5,
                4),

            new(
                new DateTimeOffset(
                    2026,
                    7,
                    8,
                    10,
                    0,
                    0,
                    TimeSpan.Zero),
                45,
                6,
                7),

            new(
                new DateTimeOffset(
                    2026,
                    7,
                    9,
                    10,
                    0,
                    0,
                    TimeSpan.Zero),
                60,
                9,
                9),
        ];

        progressQuery
            .GetMonthlyDataAsync(
                userId,
                Arg.Any<DateTimeOffset>(),
                Arg.Any<DateTimeOffset>(),
                Arg.Any<CancellationToken>())
            .Returns(workouts);

        // Act
        MonthlyProgressResponse response =
            await progressService.GetMonthlyAsync(
                userId,
                query);

        // Assert
        WeeklyProgressResponse secondWeek =
            response.Weeks[1];

        Assert.Equal(
            135,
            secondWeek.TotalDurationMinutes);

        Assert.Equal(
            3,
            secondWeek.WorkoutCount);

        Assert.Equal(
            6.67m,
            secondWeek.AverageDifficulty);

        Assert.Equal(
            6.67m,
            secondWeek.AverageFatigue);
    }

    [Fact]
    public async Task GetMonthlyAsync_WithWorkoutOnWeekBoundary_AssignsWorkoutToCorrectWeek()
    {
        // Arrange
        Guid userId = Guid.NewGuid();

        var query = new MonthlyProgressQuery
        {
            Year = 2026,
            Month = 7,
        };

        IReadOnlyList<WorkoutProgressData> workouts =
        [
            new(
                new DateTimeOffset(
                    2026,
                    7,
                    5,
                    23,
                    59,
                    59,
                    TimeSpan.Zero),
                30,
                5,
                5),

            new(
                new DateTimeOffset(
                    2026,
                    7,
                    6,
                    0,
                    0,
                    0,
                    TimeSpan.Zero),
                60,
                8,
                7),
        ];

        progressQuery
            .GetMonthlyDataAsync(
                userId,
                Arg.Any<DateTimeOffset>(),
                Arg.Any<DateTimeOffset>(),
                Arg.Any<CancellationToken>())
            .Returns(workouts);

        // Act
        MonthlyProgressResponse response =
            await progressService.GetMonthlyAsync(
                userId,
                query);

        // Assert
        Assert.Equal(
            30,
            response.Weeks[0]
                .TotalDurationMinutes);

        Assert.Equal(
            1,
            response.Weeks[0]
                .WorkoutCount);

        Assert.Equal(
            60,
            response.Weeks[1]
                .TotalDurationMinutes);

        Assert.Equal(
            1,
            response.Weeks[1]
                .WorkoutCount);
    }

    [Fact]
    public async Task GetMonthlyAsync_ForMonthStartingOnMonday_ReturnsFullFirstWeek()
    {
        // Arrange
        Guid userId = Guid.NewGuid();

        var query = new MonthlyProgressQuery
        {
            Year = 2026,
            Month = 6,
        };

        progressQuery
            .GetMonthlyDataAsync(
                userId,
                Arg.Any<DateTimeOffset>(),
                Arg.Any<DateTimeOffset>(),
                Arg.Any<CancellationToken>())
            .Returns(
                Array.Empty<WorkoutProgressData>());

        // Act
        MonthlyProgressResponse response =
            await progressService.GetMonthlyAsync(
                userId,
                query);

        // Assert
        Assert.Equal(
            new DateOnly(2026, 6, 1),
            response.Weeks[0].StartDate);

        Assert.Equal(
            new DateOnly(2026, 6, 7),
            response.Weeks[0].EndDate);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(13)]
    public async Task GetMonthlyAsync_WithInvalidMonth_ThrowsRequestValidationException(
        int month)
    {
        // Arrange
        var query = new MonthlyProgressQuery
        {
            Year = 2026,
            Month = month,
        };

        // Act
        Task Action()
        {
            return progressService.GetMonthlyAsync(
                Guid.NewGuid(),
                query);
        }

        // Assert
        RequestValidationException exception =
            await Assert.ThrowsAsync<
                RequestValidationException>(Action);

        Assert.Equal(
            "The progress query is invalid.",
            exception.Message);

        Assert.Contains(
            "Month must be between 1 and 12.",
            exception.Errors);

        await progressQuery.DidNotReceive()
            .GetMonthlyDataAsync(
                Arg.Any<Guid>(),
                Arg.Any<DateTimeOffset>(),
                Arg.Any<DateTimeOffset>(),
                Arg.Any<CancellationToken>());
    }

    [Theory]
    [InlineData(0)]
    [InlineData(9999)]
    public async Task GetMonthlyAsync_WithInvalidYear_ThrowsRequestValidationException(
        int year)
    {
        // Arrange
        var query = new MonthlyProgressQuery
        {
            Year = year,
            Month = 7,
        };

        // Act
        Task Action()
        {
            return progressService.GetMonthlyAsync(
                Guid.NewGuid(),
                query);
        }

        // Assert
        RequestValidationException exception =
            await Assert.ThrowsAsync<
                RequestValidationException>(Action);

        Assert.Equal(
            "The progress query is invalid.",
            exception.Message);

        Assert.Contains(
            "Year must be between 1 and 9998.",
            exception.Errors);

        await progressQuery.DidNotReceive()
            .GetMonthlyDataAsync(
                Arg.Any<Guid>(),
                Arg.Any<DateTimeOffset>(),
                Arg.Any<DateTimeOffset>(),
                Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task GetMonthlyAsync_WithInvalidYearAndMonth_ReturnsAllValidationErrors()
    {
        // Arrange
        var query = new MonthlyProgressQuery
        {
            Year = 0,
            Month = 13,
        };

        // Act
        Task Action()
        {
            return progressService.GetMonthlyAsync(
                Guid.NewGuid(),
                query);
        }

        // Assert
        RequestValidationException exception =
            await Assert.ThrowsAsync<
                RequestValidationException>(Action);

        Assert.Equal(2, exception.Errors.Count);

        Assert.Contains(
            "Year must be between 1 and 9998.",
            exception.Errors);

        Assert.Contains(
            "Month must be between 1 and 12.",
            exception.Errors);
    }

    [Fact]
    public async Task GetMonthlyAsync_UsesRequestedUserAndUtcMonthBoundaries()
    {
        // Arrange
        Guid userId = Guid.NewGuid();

        var query = new MonthlyProgressQuery
        {
            Year = 2026,
            Month = 12,
        };

        progressQuery
            .GetMonthlyDataAsync(
                userId,
                new DateTimeOffset(
                    2026,
                    12,
                    1,
                    0,
                    0,
                    0,
                    TimeSpan.Zero),
                new DateTimeOffset(
                    2027,
                    1,
                    1,
                    0,
                    0,
                    0,
                    TimeSpan.Zero),
                Arg.Any<CancellationToken>())
            .Returns(
                Array.Empty<WorkoutProgressData>());

        // Act
        await progressService.GetMonthlyAsync(
            userId,
            query);

        // Assert
        await progressQuery.Received(1)
            .GetMonthlyDataAsync(
                userId,
                new DateTimeOffset(
                    2026,
                    12,
                    1,
                    0,
                    0,
                    0,
                    TimeSpan.Zero),
                new DateTimeOffset(
                    2027,
                    1,
                    1,
                    0,
                    0,
                    0,
                    TimeSpan.Zero),
                Arg.Any<CancellationToken>());
    }
}
