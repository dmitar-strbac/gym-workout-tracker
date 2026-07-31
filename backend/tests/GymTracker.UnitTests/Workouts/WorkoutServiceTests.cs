using GymTracker.Application.Common.Exceptions;
using GymTracker.Application.Workouts.Contracts;
using GymTracker.Application.Workouts.Interfaces;
using GymTracker.Application.Workouts.Services;
using GymTracker.Domain.Workouts;
using NSubstitute;

namespace GymTracker.UnitTests.Workouts;

public sealed class WorkoutServiceTests
{
    private static readonly DateTimeOffset CurrentTime =
        new(2026, 7, 30, 18, 0, 0, TimeSpan.Zero);

    private readonly IWorkoutRepository workoutRepository;
    private readonly WorkoutService workoutService;

    public WorkoutServiceTests()
    {
        workoutRepository =
            Substitute.For<IWorkoutRepository>();

        workoutService = new WorkoutService(
            workoutRepository,
            new FixedTimeProvider(CurrentTime));
    }

    [Fact]
    public async Task CreateAsync_WithValidRequest_CreatesAndReturnsWorkout()
    {
        // Arrange
        Guid userId = Guid.NewGuid();

        var request = new CreateWorkoutRequest(
            WorkoutType.StrengthTraining,
            75,
            540,
            8,
            7,
            CurrentTime.AddHours(-2),
            "  Upper body workout  ");

        Workout? addedWorkout = null;

        workoutRepository
            .When(repository =>
                repository.Add(
                    Arg.Any<Workout>()))
            .Do(call =>
                addedWorkout =
                    call.Arg<Workout>());

        // Act
        WorkoutResponse response =
            await workoutService.CreateAsync(
                userId,
                request);

        // Assert
        Assert.NotNull(addedWorkout);
        Assert.NotEqual(Guid.Empty, response.Id);
        Assert.Equal(userId, addedWorkout.UserId);
        Assert.Equal(request.Type, response.Type);
        Assert.Equal(
            request.DurationMinutes,
            response.DurationMinutes);

        Assert.Equal(
            request.CaloriesBurned,
            response.CaloriesBurned);

        Assert.Equal(
            request.Difficulty,
            response.Difficulty);

        Assert.Equal(
            request.Fatigue,
            response.Fatigue);

        Assert.Equal(
            request.PerformedAt.ToUniversalTime(),
            response.PerformedAt);

        Assert.Equal(
            "Upper body workout",
            response.Notes);

        Assert.Equal(
            CurrentTime,
            response.CreatedAtUtc);

        Assert.Null(response.UpdatedAtUtc);

        workoutRepository.Received(1)
            .Add(Arg.Any<Workout>());

        await workoutRepository.Received(1)
            .SaveChangesAsync(
                Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task CreateAsync_WithEmptyNotes_NormalizesNotesToNull()
    {
        // Arrange
        Guid userId = Guid.NewGuid();

        var request = new CreateWorkoutRequest(
            WorkoutType.Cardio,
            30,
            250,
            5,
            6,
            CurrentTime.AddHours(-1),
            "   ");

        // Act
        WorkoutResponse response =
            await workoutService.CreateAsync(
                userId,
                request);

        // Assert
        Assert.Null(response.Notes);
    }

    [Fact]
    public async Task CreateAsync_WithFutureDate_ThrowsRequestValidationException()
    {
        // Arrange
        var request = new CreateWorkoutRequest(
            WorkoutType.Cardio,
            30,
            250,
            5,
            6,
            CurrentTime.AddMinutes(1),
            null);

        // Act
        Task Action()
        {
            return workoutService.CreateAsync(
                Guid.NewGuid(),
                request);
        }

        // Assert
        RequestValidationException exception =
            await Assert.ThrowsAsync<
                RequestValidationException>(Action);

        Assert.Equal(
            "The workout data is invalid.",
            exception.Message);

        Assert.Contains(
            "Workout date and time cannot be in the future.",
            exception.Errors);

        workoutRepository.DidNotReceive()
            .Add(Arg.Any<Workout>());

        await workoutRepository.DidNotReceive()
            .SaveChangesAsync(
                Arg.Any<CancellationToken>());
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1441)]
    public async Task CreateAsync_WithInvalidDuration_ThrowsRequestValidationException(
        int durationMinutes)
    {
        // Arrange
        var request = new CreateWorkoutRequest(
            WorkoutType.Flexibility,
            durationMinutes,
            100,
            4,
            3,
            CurrentTime.AddHours(-1),
            null);

        // Act
        Task Action()
        {
            return workoutService.CreateAsync(
                Guid.NewGuid(),
                request);
        }

        // Assert
        RequestValidationException exception =
            await Assert.ThrowsAsync<
                RequestValidationException>(Action);

        Assert.Contains(
            "Duration must be between 1 and 1440 minutes.",
            exception.Errors);
    }

    [Fact]
    public async Task GetAllAsync_WithFilters_ReturnsMappedWorkouts()
    {
        // Arrange
        Guid userId = Guid.NewGuid();

        DateTimeOffset from =
            CurrentTime.AddDays(-7);

        DateTimeOffset to =
            CurrentTime.AddDays(1);

        var query = new WorkoutQueryParameters
        {
            From = from,
            To = to,
            Type = WorkoutType.Cardio,
        };

        Workout firstWorkout = CreateWorkout(
            userId,
            WorkoutType.Cardio,
            CurrentTime.AddHours(-1));

        Workout secondWorkout = CreateWorkout(
            userId,
            WorkoutType.Cardio,
            CurrentTime.AddDays(-1));

        IReadOnlyList<Workout> workouts =
        [
            firstWorkout,
            secondWorkout,
        ];

        workoutRepository
            .GetAllAsync(
                userId,
                from.ToUniversalTime(),
                to.ToUniversalTime(),
                WorkoutType.Cardio,
                Arg.Any<CancellationToken>())
            .Returns(workouts);

        // Act
        IReadOnlyList<WorkoutResponse> response =
            await workoutService.GetAllAsync(
                userId,
                query);

        // Assert
        Assert.Equal(2, response.Count);
        Assert.Equal(
            firstWorkout.Id,
            response[0].Id);

        Assert.Equal(
            secondWorkout.Id,
            response[1].Id);

        await workoutRepository.Received(1)
            .GetAllAsync(
                userId,
                from.ToUniversalTime(),
                to.ToUniversalTime(),
                WorkoutType.Cardio,
                Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task GetAllAsync_WithInvalidDateRange_ThrowsRequestValidationException()
    {
        // Arrange
        var query = new WorkoutQueryParameters
        {
            From = CurrentTime,
            To = CurrentTime,
        };

        // Act
        Task Action()
        {
            return workoutService.GetAllAsync(
                Guid.NewGuid(),
                query);
        }

        // Assert
        RequestValidationException exception =
            await Assert.ThrowsAsync<
                RequestValidationException>(Action);

        Assert.Equal(
            "The workout query is invalid.",
            exception.Message);

        Assert.Contains(
            "The 'from' date must be earlier than the 'to' date.",
            exception.Errors);

        await workoutRepository.DidNotReceive()
            .GetAllAsync(
                Arg.Any<Guid>(),
                Arg.Any<DateTimeOffset?>(),
                Arg.Any<DateTimeOffset?>(),
                Arg.Any<WorkoutType?>(),
                Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task GetByIdAsync_WhenWorkoutExists_ReturnsWorkout()
    {
        // Arrange
        Guid userId = Guid.NewGuid();

        Workout workout = CreateWorkout(
            userId,
            WorkoutType.StrengthTraining,
            CurrentTime.AddHours(-2));

        workoutRepository
            .GetByIdAsync(
                workout.Id,
                userId,
                Arg.Any<CancellationToken>())
            .Returns(workout);

        // Act
        WorkoutResponse response =
            await workoutService.GetByIdAsync(
                userId,
                workout.Id);

        // Assert
        Assert.Equal(workout.Id, response.Id);
        Assert.Equal(workout.Type, response.Type);
        Assert.Equal(
            workout.DurationMinutes,
            response.DurationMinutes);
    }

    [Fact]
    public async Task GetByIdAsync_WhenWorkoutDoesNotExist_ThrowsNotFoundException()
    {
        // Arrange
        Guid userId = Guid.NewGuid();
        Guid workoutId = Guid.NewGuid();

        workoutRepository
            .GetByIdAsync(
                workoutId,
                userId,
                Arg.Any<CancellationToken>())
            .Returns((Workout?)null);

        // Act
        Task Action()
        {
            return workoutService.GetByIdAsync(
                userId,
                workoutId);
        }

        // Assert
        NotFoundException exception =
            await Assert.ThrowsAsync<
                NotFoundException>(Action);

        Assert.Equal(
            "The requested workout could not be found.",
            exception.Message);
    }

    [Fact]
    public async Task UpdateAsync_WithValidRequest_UpdatesAndReturnsWorkout()
    {
        // Arrange
        Guid userId = Guid.NewGuid();

        Workout workout = CreateWorkout(
            userId,
            WorkoutType.Cardio,
            CurrentTime.AddDays(-1));

        var request = new UpdateWorkoutRequest(
            WorkoutType.StrengthTraining,
            90,
            650,
            9,
            8,
            CurrentTime.AddHours(-3),
            "  Updated workout  ");

        workoutRepository
            .GetForUpdateAsync(
                workout.Id,
                userId,
                Arg.Any<CancellationToken>())
            .Returns(workout);

        // Act
        WorkoutResponse response =
            await workoutService.UpdateAsync(
                userId,
                workout.Id,
                request);

        // Assert
        Assert.Equal(
            WorkoutType.StrengthTraining,
            response.Type);

        Assert.Equal(90, response.DurationMinutes);
        Assert.Equal(650, response.CaloriesBurned);
        Assert.Equal(9, response.Difficulty);
        Assert.Equal(8, response.Fatigue);
        Assert.Equal(
            "Updated workout",
            response.Notes);

        Assert.Equal(
            CurrentTime,
            response.UpdatedAtUtc);

        await workoutRepository.Received(1)
            .SaveChangesAsync(
                Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task UpdateAsync_WhenWorkoutDoesNotExist_ThrowsNotFoundException()
    {
        // Arrange
        Guid userId = Guid.NewGuid();
        Guid workoutId = Guid.NewGuid();

        var request = new UpdateWorkoutRequest(
            WorkoutType.Cardio,
            45,
            350,
            6,
            7,
            CurrentTime.AddHours(-1),
            null);

        workoutRepository
            .GetForUpdateAsync(
                workoutId,
                userId,
                Arg.Any<CancellationToken>())
            .Returns((Workout?)null);

        // Act
        Task Action()
        {
            return workoutService.UpdateAsync(
                userId,
                workoutId,
                request);
        }

        // Assert
        await Assert.ThrowsAsync<
            NotFoundException>(Action);

        await workoutRepository.DidNotReceive()
            .SaveChangesAsync(
                Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task DeleteAsync_WhenWorkoutExists_RemovesWorkout()
    {
        // Arrange
        Guid userId = Guid.NewGuid();

        Workout workout = CreateWorkout(
            userId,
            WorkoutType.Flexibility,
            CurrentTime.AddHours(-1));

        workoutRepository
            .GetForUpdateAsync(
                workout.Id,
                userId,
                Arg.Any<CancellationToken>())
            .Returns(workout);

        // Act
        await workoutService.DeleteAsync(
            userId,
            workout.Id);

        // Assert
        workoutRepository.Received(1)
            .Remove(workout);

        await workoutRepository.Received(1)
            .SaveChangesAsync(
                Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task DeleteAsync_WhenWorkoutDoesNotExist_ThrowsNotFoundException()
    {
        // Arrange
        Guid userId = Guid.NewGuid();
        Guid workoutId = Guid.NewGuid();

        workoutRepository
            .GetForUpdateAsync(
                workoutId,
                userId,
                Arg.Any<CancellationToken>())
            .Returns((Workout?)null);

        // Act
        Task Action()
        {
            return workoutService.DeleteAsync(
                userId,
                workoutId);
        }

        // Assert
        await Assert.ThrowsAsync<
            NotFoundException>(Action);

        workoutRepository.DidNotReceive()
            .Remove(Arg.Any<Workout>());

        await workoutRepository.DidNotReceive()
            .SaveChangesAsync(
                Arg.Any<CancellationToken>());
    }

    private static Workout CreateWorkout(
        Guid userId,
        WorkoutType type,
        DateTimeOffset performedAt)
    {
        return new Workout(
            userId,
            type,
            60,
            400,
            7,
            6,
            performedAt,
            "Workout notes",
            CurrentTime.AddDays(-2));
    }

    private sealed class FixedTimeProvider(
        DateTimeOffset currentTime)
        : TimeProvider
    {
        public override DateTimeOffset GetUtcNow()
        {
            return currentTime;
        }
    }
}
