using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using GymTracker.Application.Authentication.Contracts;
using GymTracker.Application.Progress.Contracts;
using GymTracker.Application.Workouts.Contracts;
using GymTracker.Domain.Workouts;
using GymTracker.IntegrationTests.Infrastructure;

namespace GymTracker.IntegrationTests.Progress;

public sealed class ProgressEndpointsTests
    : IClassFixture<GymTrackerWebApplicationFactory>
{
    private static readonly JsonSerializerOptions JsonOptions =
        CreateJsonOptions();

    private readonly GymTrackerWebApplicationFactory factory;

    public ProgressEndpointsTests(
        GymTrackerWebApplicationFactory factory)
    {
        this.factory = factory;
    }

    [Fact]
    public async Task GetMonthlyProgress_WithoutToken_ReturnsUnauthorized()
    {
        // Arrange
        using HttpClient client =
            factory.CreateClient();

        // Act
        HttpResponseMessage response =
            await client.GetAsync(
                "/api/progress/monthly?year=2026&month=7");

        // Assert
        Assert.Equal(
            HttpStatusCode.Unauthorized,
            response.StatusCode);
    }

    [Fact]
    public async Task GetMonthlyProgress_WithInvalidMonth_ReturnsBadRequest()
    {
        // Arrange
        using HttpClient client =
            await CreateAuthenticatedClientAsync();

        // Act
        HttpResponseMessage response =
            await client.GetAsync(
                "/api/progress/monthly?year=2026&month=13");

        // Assert
        Assert.Equal(
            HttpStatusCode.BadRequest,
            response.StatusCode);
    }

    [Fact]
    public async Task GetMonthlyProgress_WithInvalidYear_ReturnsBadRequest()
    {
        // Arrange
        using HttpClient client =
            await CreateAuthenticatedClientAsync();

        // Act
        HttpResponseMessage response =
            await client.GetAsync(
                "/api/progress/monthly?year=9999&month=7");

        // Assert
        Assert.Equal(
            HttpStatusCode.BadRequest,
            response.StatusCode);
    }

    [Fact]
    public async Task GetMonthlyProgress_WithoutWorkouts_ReturnsEmptyWeeklyStatistics()
    {
        // Arrange
        using HttpClient client =
            await CreateAuthenticatedClientAsync();

        // Act
        HttpResponseMessage response =
            await client.GetAsync(
                "/api/progress/monthly?year=2024&month=2");

        // Assert
        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode);

        MonthlyProgressResponse? progress =
            await response.Content
                .ReadFromJsonAsync<
                    MonthlyProgressResponse>(
                    JsonOptions);

        Assert.NotNull(progress);
        Assert.Equal(2024, progress.Year);
        Assert.Equal(2, progress.Month);
        Assert.Equal(5, progress.Weeks.Count);

        Assert.All(
            progress.Weeks,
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
            new DateOnly(2024, 2, 1),
            progress.Weeks[0].StartDate);

        Assert.Equal(
            new DateOnly(2024, 2, 4),
            progress.Weeks[0].EndDate);

        Assert.Equal(
            new DateOnly(2024, 2, 26),
            progress.Weeks[^1].StartDate);

        Assert.Equal(
            new DateOnly(2024, 2, 29),
            progress.Weeks[^1].EndDate);
    }

    [Fact]
    public async Task GetMonthlyProgress_WithWorkouts_ReturnsCalculatedWeeklyStatistics()
    {
        // Arrange
        using HttpClient client =
            await CreateAuthenticatedClientAsync();

        await CreateWorkoutAsync(
            client,
            new CreateWorkoutRequest(
                WorkoutType.Cardio,
                60,
                450,
                8,
                7,
                new DateTimeOffset(
                    2026,
                    7,
                    1,
                    10,
                    0,
                    0,
                    TimeSpan.Zero),
                "First workout"));

        await CreateWorkoutAsync(
            client,
            new CreateWorkoutRequest(
                WorkoutType.StrengthTraining,
                30,
                300,
                6,
                5,
                new DateTimeOffset(
                    2026,
                    7,
                    5,
                    18,
                    0,
                    0,
                    TimeSpan.Zero),
                "Second workout"));

        await CreateWorkoutAsync(
            client,
            new CreateWorkoutRequest(
                WorkoutType.Flexibility,
                90,
                250,
                9,
                8,
                new DateTimeOffset(
                    2026,
                    7,
                    13,
                    12,
                    0,
                    0,
                    TimeSpan.Zero),
                "Third workout"));

        await CreateWorkoutAsync(
            client,
            new CreateWorkoutRequest(
                WorkoutType.Cardio,
                45,
                350,
                7,
                6,
                new DateTimeOffset(
                    2026,
                    7,
                    15,
                    17,
                    0,
                    0,
                    TimeSpan.Zero),
                "Fourth workout"));

        // Act
        HttpResponseMessage response =
            await client.GetAsync(
                "/api/progress/monthly?year=2026&month=7");

        // Assert
        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode);

        MonthlyProgressResponse? progress =
            await response.Content
                .ReadFromJsonAsync<
                    MonthlyProgressResponse>(
                    JsonOptions);

        Assert.NotNull(progress);
        Assert.Equal(2026, progress.Year);
        Assert.Equal(7, progress.Month);
        Assert.Equal(5, progress.Weeks.Count);

        WeeklyProgressResponse firstWeek =
            progress.Weeks[0];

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
            progress.Weeks[1];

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
            progress.Weeks[2];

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
    }

    [Fact]
    public async Task GetMonthlyProgress_ReturnsOnlyAuthenticatedUsersWorkouts()
    {
        // Arrange
        using HttpClient firstClient =
            await CreateAuthenticatedClientAsync();

        using HttpClient secondClient =
            await CreateAuthenticatedClientAsync();

        await CreateWorkoutAsync(
            firstClient,
            new CreateWorkoutRequest(
                WorkoutType.Cardio,
                60,
                400,
                8,
                7,
                new DateTimeOffset(
                    2026,
                    7,
                    7,
                    10,
                    0,
                    0,
                    TimeSpan.Zero),
                "First user's workout"));

        await CreateWorkoutAsync(
            secondClient,
            new CreateWorkoutRequest(
                WorkoutType.StrengthTraining,
                180,
                900,
                10,
                10,
                new DateTimeOffset(
                    2026,
                    7,
                    8,
                    10,
                    0,
                    0,
                    TimeSpan.Zero),
                "Second user's workout"));

        // Act
        HttpResponseMessage response =
            await firstClient.GetAsync(
                "/api/progress/monthly?year=2026&month=7");

        // Assert
        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode);

        MonthlyProgressResponse? progress =
            await response.Content
                .ReadFromJsonAsync<
                    MonthlyProgressResponse>(
                    JsonOptions);

        Assert.NotNull(progress);

        WeeklyProgressResponse secondWeek =
            progress.Weeks[1];

        Assert.Equal(
            60,
            secondWeek.TotalDurationMinutes);

        Assert.Equal(
            1,
            secondWeek.WorkoutCount);

        Assert.Equal(
            8m,
            secondWeek.AverageDifficulty);

        Assert.Equal(
            7m,
            secondWeek.AverageFatigue);
    }

    [Fact]
    public async Task GetMonthlyProgress_ExcludesWorkoutsOutsideRequestedMonth()
    {
        // Arrange
        using HttpClient client =
            await CreateAuthenticatedClientAsync();

        await CreateWorkoutAsync(
            client,
            new CreateWorkoutRequest(
                WorkoutType.Cardio,
                60,
                400,
                8,
                7,
                new DateTimeOffset(
                    2025,
                    7,
                    31,
                    23,
                    59,
                    59,
                    TimeSpan.Zero),
                "July workout"));

        await CreateWorkoutAsync(
            client,
            new CreateWorkoutRequest(
                WorkoutType.Cardio,
                120,
                700,
                9,
                8,
                new DateTimeOffset(
                    2025,
                    8,
                    1,
                    0,
                    0,
                    0,
                    TimeSpan.Zero),
                "August workout"));

        // Act
        HttpResponseMessage response =
            await client.GetAsync(
                "/api/progress/monthly?year=2025&month=7");

        // Assert
        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode);

        MonthlyProgressResponse? progress =
            await response.Content
                .ReadFromJsonAsync<
                    MonthlyProgressResponse>(
                    JsonOptions);

        Assert.NotNull(progress);

        int totalDuration =
            progress.Weeks.Sum(week =>
                week.TotalDurationMinutes);

        int totalWorkoutCount =
            progress.Weeks.Sum(week =>
                week.WorkoutCount);

        Assert.Equal(60, totalDuration);
        Assert.Equal(1, totalWorkoutCount);
    }

    [Fact]
    public async Task GetMonthlyProgress_UpdatesAfterWorkoutIsDeleted()
    {
        // Arrange
        using HttpClient client =
            await CreateAuthenticatedClientAsync();

        WorkoutResponse workout =
            await CreateWorkoutAsync(
                client,
                new CreateWorkoutRequest(
                    WorkoutType.Cardio,
                    60,
                    400,
                    8,
                    7,
                    new DateTimeOffset(
                        2026,
                        7,
                        7,
                        10,
                        0,
                        0,
                        TimeSpan.Zero),
                    "Workout to delete"));

        HttpResponseMessage deleteResponse =
            await client.DeleteAsync(
                $"/api/workouts/{workout.Id}");

        Assert.Equal(
            HttpStatusCode.NoContent,
            deleteResponse.StatusCode);

        // Act
        HttpResponseMessage response =
            await client.GetAsync(
                "/api/progress/monthly?year=2026&month=7");

        // Assert
        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode);

        MonthlyProgressResponse? progress =
            await response.Content
                .ReadFromJsonAsync<
                    MonthlyProgressResponse>(
                    JsonOptions);

        Assert.NotNull(progress);

        Assert.Equal(
            0,
            progress.Weeks.Sum(week =>
                week.TotalDurationMinutes));

        Assert.Equal(
            0,
            progress.Weeks.Sum(week =>
                week.WorkoutCount));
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
                $"progress-{uniqueValue}@example.com",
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
                .ReadFromJsonAsync<
                    WorkoutResponse>(
                    JsonOptions);

        Assert.NotNull(workout);

        return workout;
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
