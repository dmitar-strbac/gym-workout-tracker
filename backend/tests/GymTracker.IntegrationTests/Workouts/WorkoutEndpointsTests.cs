using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using GymTracker.Application.Authentication.Contracts;
using GymTracker.Application.Workouts.Contracts;
using GymTracker.Domain.Workouts;
using GymTracker.IntegrationTests.Infrastructure;

namespace GymTracker.IntegrationTests.Workouts;

public sealed class WorkoutEndpointsTests
    : IClassFixture<GymTrackerWebApplicationFactory>
{
    private static readonly JsonSerializerOptions JsonOptions =
        CreateJsonOptions();

    private readonly GymTrackerWebApplicationFactory factory;

    public WorkoutEndpointsTests(
        GymTrackerWebApplicationFactory factory)
    {
        this.factory = factory;
    }

    [Fact]
    public async Task CreateWorkout_WithoutToken_ReturnsUnauthorized()
    {
        // Arrange
        using HttpClient client =
            factory.CreateClient();

        CreateWorkoutRequest request =
            CreateWorkoutRequest();

        // Act
        HttpResponseMessage response =
            await client.PostAsJsonAsync(
                "/api/workouts",
                request,
                JsonOptions);

        // Assert
        Assert.Equal(
            HttpStatusCode.Unauthorized,
            response.StatusCode);
    }

    [Fact]
    public async Task CreateWorkout_WithValidRequest_ReturnsCreatedWorkout()
    {
        // Arrange
        using HttpClient client =
            await CreateAuthenticatedClientAsync();

        CreateWorkoutRequest request =
            CreateWorkoutRequest();

        // Act
        HttpResponseMessage response =
            await client.PostAsJsonAsync(
                "/api/workouts",
                request,
                JsonOptions);

        // Assert
        Assert.Equal(
            HttpStatusCode.Created,
            response.StatusCode);

        Assert.NotNull(response.Headers.Location);

        WorkoutResponse? workout =
            await response.Content
                .ReadFromJsonAsync<WorkoutResponse>(
                    JsonOptions);

        Assert.NotNull(workout);
        Assert.NotEqual(Guid.Empty, workout.Id);
        Assert.Equal(request.Type, workout.Type);
        Assert.Equal(
            request.DurationMinutes,
            workout.DurationMinutes);

        Assert.Equal(
            request.CaloriesBurned,
            workout.CaloriesBurned);

        Assert.Equal(
            request.Difficulty,
            workout.Difficulty);

        Assert.Equal(
            request.Fatigue,
            workout.Fatigue);

        Assert.Equal(
            request.PerformedAt.ToUniversalTime(),
            workout.PerformedAt);

        Assert.Equal(
            request.Notes,
            workout.Notes);

        Assert.NotEqual(
            default,
            workout.CreatedAtUtc);

        Assert.Null(workout.UpdatedAtUtc);
    }

    [Fact]
    public async Task CreateWorkout_WithInvalidDifficulty_ReturnsBadRequest()
    {
        // Arrange
        using HttpClient client =
            await CreateAuthenticatedClientAsync();

        CreateWorkoutRequest request =
            CreateWorkoutRequest() with
            {
                Difficulty = 11,
            };

        // Act
        HttpResponseMessage response =
            await client.PostAsJsonAsync(
                "/api/workouts",
                request,
                JsonOptions);

        // Assert
        Assert.Equal(
            HttpStatusCode.BadRequest,
            response.StatusCode);
    }

    [Fact]
    public async Task CreateWorkout_WithFutureDate_ReturnsBadRequest()
    {
        // Arrange
        using HttpClient client =
            await CreateAuthenticatedClientAsync();

        CreateWorkoutRequest request =
            CreateWorkoutRequest() with
            {
                PerformedAt =
                    DateTimeOffset.UtcNow.AddDays(1),
            };

        // Act
        HttpResponseMessage response =
            await client.PostAsJsonAsync(
                "/api/workouts",
                request,
                JsonOptions);

        // Assert
        Assert.Equal(
            HttpStatusCode.BadRequest,
            response.StatusCode);
    }

    [Fact]
    public async Task GetAllWorkouts_ReturnsOnlyAuthenticatedUsersWorkouts()
    {
        // Arrange
        using HttpClient firstClient =
            await CreateAuthenticatedClientAsync();

        using HttpClient secondClient =
            await CreateAuthenticatedClientAsync();

        WorkoutResponse firstWorkout =
            await CreateWorkoutAsync(
                firstClient,
                CreateWorkoutRequest() with
                {
                    Type = WorkoutType.Cardio,
                    Notes = "First user's workout",
                });

        await CreateWorkoutAsync(
            secondClient,
            CreateWorkoutRequest() with
            {
                Type = WorkoutType.Flexibility,
                Notes = "Second user's workout",
            });

        // Act
        HttpResponseMessage response =
            await firstClient.GetAsync(
                "/api/workouts");

        // Assert
        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode);

        IReadOnlyList<WorkoutResponse>? workouts =
            await response.Content
                .ReadFromJsonAsync<
                    IReadOnlyList<WorkoutResponse>>(
                    JsonOptions);

        Assert.NotNull(workouts);
        Assert.Contains(
            workouts,
            workout =>
                workout.Id == firstWorkout.Id);

        Assert.DoesNotContain(
            workouts,
            workout =>
                workout.Notes
                == "Second user's workout");
    }

    [Fact]
    public async Task GetAllWorkouts_WithTypeFilter_ReturnsMatchingWorkouts()
    {
        // Arrange
        using HttpClient client =
            await CreateAuthenticatedClientAsync();

        WorkoutResponse cardioWorkout =
            await CreateWorkoutAsync(
                client,
                CreateWorkoutRequest() with
                {
                    Type = WorkoutType.Cardio,
                    Notes = "Cardio workout",
                });

        await CreateWorkoutAsync(
            client,
            CreateWorkoutRequest() with
            {
                Type =
                    WorkoutType.StrengthTraining,
                Notes = "Strength workout",
            });

        // Act
        HttpResponseMessage response =
            await client.GetAsync(
                "/api/workouts?type=cardio");

        // Assert
        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode);

        IReadOnlyList<WorkoutResponse>? workouts =
            await response.Content
                .ReadFromJsonAsync<
                    IReadOnlyList<WorkoutResponse>>(
                    JsonOptions);

        Assert.NotNull(workouts);
        Assert.Contains(
            workouts,
            workout =>
                workout.Id == cardioWorkout.Id);

        Assert.All(
            workouts,
            workout =>
                Assert.Equal(
                    WorkoutType.Cardio,
                    workout.Type));
    }

    [Fact]
    public async Task GetAllWorkouts_WithDateRange_ReturnsMatchingWorkouts()
    {
        // Arrange
        using HttpClient client =
            await CreateAuthenticatedClientAsync();

        DateTimeOffset recentDate =
            DateTimeOffset.UtcNow.AddDays(-2);

        DateTimeOffset oldDate =
            DateTimeOffset.UtcNow.AddMonths(-2);

        WorkoutResponse recentWorkout =
            await CreateWorkoutAsync(
                client,
                CreateWorkoutRequest() with
                {
                    PerformedAt = recentDate,
                    Notes = "Recent workout",
                });

        await CreateWorkoutAsync(
            client,
            CreateWorkoutRequest() with
            {
                PerformedAt = oldDate,
                Notes = "Old workout",
            });

        DateTimeOffset from =
            DateTimeOffset.UtcNow.AddDays(-7);

        DateTimeOffset to =
            DateTimeOffset.UtcNow.AddDays(1);

        string requestUri =
            $"/api/workouts"
            + $"?from={Uri.EscapeDataString(from.ToString("O"))}"
            + $"&to={Uri.EscapeDataString(to.ToString("O"))}";

        // Act
        HttpResponseMessage response =
            await client.GetAsync(requestUri);

        // Assert
        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode);

        IReadOnlyList<WorkoutResponse>? workouts =
            await response.Content
                .ReadFromJsonAsync<
                    IReadOnlyList<WorkoutResponse>>(
                    JsonOptions);

        Assert.NotNull(workouts);
        Assert.Contains(
            workouts,
            workout =>
                workout.Id == recentWorkout.Id);

        Assert.DoesNotContain(
            workouts,
            workout =>
                workout.Notes == "Old workout");
    }

    [Fact]
    public async Task GetWorkoutById_WhenWorkoutExists_ReturnsWorkout()
    {
        // Arrange
        using HttpClient client =
            await CreateAuthenticatedClientAsync();

        WorkoutResponse createdWorkout =
            await CreateWorkoutAsync(
                client,
                CreateWorkoutRequest());

        // Act
        HttpResponseMessage response =
            await client.GetAsync(
                $"/api/workouts/{createdWorkout.Id}");

        // Assert
        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode);

        WorkoutResponse? workout =
            await response.Content
                .ReadFromJsonAsync<WorkoutResponse>(
                    JsonOptions);

        Assert.NotNull(workout);
        Assert.Equal(
            createdWorkout.Id,
            workout.Id);
    }

    [Fact]
    public async Task GetWorkoutById_ForAnotherUsersWorkout_ReturnsNotFound()
    {
        // Arrange
        using HttpClient ownerClient =
            await CreateAuthenticatedClientAsync();

        using HttpClient otherClient =
            await CreateAuthenticatedClientAsync();

        WorkoutResponse workout =
            await CreateWorkoutAsync(
                ownerClient,
                CreateWorkoutRequest());

        // Act
        HttpResponseMessage response =
            await otherClient.GetAsync(
                $"/api/workouts/{workout.Id}");

        // Assert
        Assert.Equal(
            HttpStatusCode.NotFound,
            response.StatusCode);
    }

    [Fact]
    public async Task UpdateWorkout_WithValidRequest_ReturnsUpdatedWorkout()
    {
        // Arrange
        using HttpClient client =
            await CreateAuthenticatedClientAsync();

        WorkoutResponse createdWorkout =
            await CreateWorkoutAsync(
                client,
                CreateWorkoutRequest());

        var updateRequest =
            new UpdateWorkoutRequest(
                WorkoutType.Flexibility,
                45,
                220,
                4,
                5,
                DateTimeOffset.UtcNow.AddHours(-3),
                "Updated notes");

        // Act
        HttpResponseMessage response =
            await client.PutAsJsonAsync(
                $"/api/workouts/{createdWorkout.Id}",
                updateRequest,
                JsonOptions);

        // Assert
        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode);

        WorkoutResponse? updatedWorkout =
            await response.Content
                .ReadFromJsonAsync<WorkoutResponse>(
                    JsonOptions);

        Assert.NotNull(updatedWorkout);
        Assert.Equal(
            createdWorkout.Id,
            updatedWorkout.Id);

        Assert.Equal(
            WorkoutType.Flexibility,
            updatedWorkout.Type);

        Assert.Equal(
            45,
            updatedWorkout.DurationMinutes);

        Assert.Equal(
            220,
            updatedWorkout.CaloriesBurned);

        Assert.Equal(
            "Updated notes",
            updatedWorkout.Notes);

        Assert.NotNull(
            updatedWorkout.UpdatedAtUtc);
    }

    [Fact]
    public async Task UpdateWorkout_ForAnotherUsersWorkout_ReturnsNotFound()
    {
        // Arrange
        using HttpClient ownerClient =
            await CreateAuthenticatedClientAsync();

        using HttpClient otherClient =
            await CreateAuthenticatedClientAsync();

        WorkoutResponse workout =
            await CreateWorkoutAsync(
                ownerClient,
                CreateWorkoutRequest());

        var updateRequest =
            new UpdateWorkoutRequest(
                WorkoutType.Cardio,
                40,
                300,
                6,
                6,
                DateTimeOffset.UtcNow.AddHours(-2),
                null);

        // Act
        HttpResponseMessage response =
            await otherClient.PutAsJsonAsync(
                $"/api/workouts/{workout.Id}",
                updateRequest,
                JsonOptions);

        // Assert
        Assert.Equal(
            HttpStatusCode.NotFound,
            response.StatusCode);
    }

    [Fact]
    public async Task DeleteWorkout_WhenWorkoutExists_ReturnsNoContent()
    {
        // Arrange
        using HttpClient client =
            await CreateAuthenticatedClientAsync();

        WorkoutResponse workout =
            await CreateWorkoutAsync(
                client,
                CreateWorkoutRequest());

        // Act
        HttpResponseMessage deleteResponse =
            await client.DeleteAsync(
                $"/api/workouts/{workout.Id}");

        HttpResponseMessage getResponse =
            await client.GetAsync(
                $"/api/workouts/{workout.Id}");

        // Assert
        Assert.Equal(
            HttpStatusCode.NoContent,
            deleteResponse.StatusCode);

        Assert.Equal(
            HttpStatusCode.NotFound,
            getResponse.StatusCode);
    }

    [Fact]
    public async Task DeleteWorkout_ForAnotherUsersWorkout_ReturnsNotFound()
    {
        // Arrange
        using HttpClient ownerClient =
            await CreateAuthenticatedClientAsync();

        using HttpClient otherClient =
            await CreateAuthenticatedClientAsync();

        WorkoutResponse workout =
            await CreateWorkoutAsync(
                ownerClient,
                CreateWorkoutRequest());

        // Act
        HttpResponseMessage response =
            await otherClient.DeleteAsync(
                $"/api/workouts/{workout.Id}");

        // Assert
        Assert.Equal(
            HttpStatusCode.NotFound,
            response.StatusCode);

        HttpResponseMessage ownerResponse =
            await ownerClient.GetAsync(
                $"/api/workouts/{workout.Id}");

        Assert.Equal(
            HttpStatusCode.OK,
            ownerResponse.StatusCode);
    }

    private async Task<HttpClient>
        CreateAuthenticatedClientAsync()
    {
        HttpClient client =
            factory.CreateClient();

        string uniqueValue =
            Guid.NewGuid().ToString("N");

        var registerRequest = new RegisterRequest
        {
            FirstName = "Dmitar",
            LastName = "Strbac",
            Email =
                $"workout-{uniqueValue}@example.com",
            Password = "Password123",
        };

        HttpResponseMessage response =
            await client.PostAsJsonAsync(
                "/api/auth/register",
                registerRequest);

        Assert.Equal(
            HttpStatusCode.Created,
            response.StatusCode);

        AuthenticationResponse? authentication =
            await response.Content
                .ReadFromJsonAsync<
                    AuthenticationResponse>();

        Assert.NotNull(authentication);

        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue(
                "Bearer",
                authentication.AccessToken);

        return client;
    }

    private static async Task<WorkoutResponse>
        CreateWorkoutAsync(
            HttpClient client,
            CreateWorkoutRequest request)
    {
        HttpResponseMessage response =
            await client.PostAsJsonAsync(
                "/api/workouts",
                request,
                JsonOptions);

        Assert.Equal(
            HttpStatusCode.Created,
            response.StatusCode);

        WorkoutResponse? workout =
            await response.Content
                .ReadFromJsonAsync<WorkoutResponse>(
                    JsonOptions);

        Assert.NotNull(workout);

        return workout;
    }

    private static CreateWorkoutRequest
        CreateWorkoutRequest()
    {
        return new CreateWorkoutRequest(
            WorkoutType.StrengthTraining,
            75,
            540,
            8,
            7,
            DateTimeOffset.UtcNow.AddHours(-2),
            "Upper body workout");
    }

    private static JsonSerializerOptions
        CreateJsonOptions()
    {
        var options =
            new JsonSerializerOptions(
                JsonSerializerDefaults.Web);

        options.Converters.Add(
            new JsonStringEnumConverter(
                JsonNamingPolicy.CamelCase,
                allowIntegerValues: false));

        return options;
    }
}
