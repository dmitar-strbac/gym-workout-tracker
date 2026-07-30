using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using GymTracker.Application.Authentication.Contracts;
using GymTracker.IntegrationTests.Infrastructure;
using GymTracker.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace GymTracker.IntegrationTests.Authentication;

public sealed class AuthenticationEndpointsTests
    : IClassFixture<GymTrackerWebApplicationFactory>
{
    private readonly GymTrackerWebApplicationFactory factory;
    private readonly HttpClient client;

    public AuthenticationEndpointsTests(
        GymTrackerWebApplicationFactory factory)
    {
        this.factory = factory;
        client = factory.CreateClient();
    }

    [Fact]
    public async Task Register_WithValidRequest_ReturnsCreatedAuthenticationResponse()
    {
        // Arrange
        RegisterRequest request =
            CreateRegisterRequest();

        // Act
        HttpResponseMessage response =
            await client.PostAsJsonAsync(
                "/api/auth/register",
                request);

        // Assert
        Assert.Equal(
            HttpStatusCode.Created,
            response.StatusCode);

        AuthenticationResponse? content =
            await response.Content
                .ReadFromJsonAsync<AuthenticationResponse>();

        Assert.NotNull(content);
        Assert.False(
            string.IsNullOrWhiteSpace(
                content.AccessToken));

        Assert.True(
            content.ExpiresAtUtc > DateTime.UtcNow);

        Assert.NotEqual(Guid.Empty, content.User.Id);
        Assert.Equal(
            request.FirstName,
            content.User.FirstName);

        Assert.Equal(
            request.LastName,
            content.User.LastName);

        Assert.Equal(
            request.Email,
            content.User.Email);
    }

    [Fact]
    public async Task Register_WithDuplicateEmail_ReturnsConflict()
    {
        // Arrange
        RegisterRequest request =
            CreateRegisterRequest();

        HttpResponseMessage firstResponse =
            await client.PostAsJsonAsync(
                "/api/auth/register",
                request);

        Assert.Equal(
            HttpStatusCode.Created,
            firstResponse.StatusCode);

        // Act
        HttpResponseMessage secondResponse =
            await client.PostAsJsonAsync(
                "/api/auth/register",
                request);

        // Assert
        Assert.Equal(
            HttpStatusCode.Conflict,
            secondResponse.StatusCode);
    }

    [Fact]
    public async Task Register_WithInvalidPassword_ReturnsBadRequest()
    {
        // Arrange
        RegisterRequest request =
            CreateRegisterRequest() with
            {
                Password = "password",
            };

        // Act
        HttpResponseMessage response =
            await client.PostAsJsonAsync(
                "/api/auth/register",
                request);

        // Assert
        Assert.Equal(
            HttpStatusCode.BadRequest,
            response.StatusCode);
    }

    [Fact]
    public async Task Login_WithValidCredentials_ReturnsAuthenticationResponse()
    {
        // Arrange
        RegisterRequest registerRequest =
            CreateRegisterRequest();

        HttpResponseMessage registerResponse =
            await client.PostAsJsonAsync(
                "/api/auth/register",
                registerRequest);

        Assert.Equal(
            HttpStatusCode.Created,
            registerResponse.StatusCode);

        var loginRequest = new LoginRequest
        {
            Email = registerRequest.Email,
            Password = registerRequest.Password,
        };

        // Act
        HttpResponseMessage loginResponse =
            await client.PostAsJsonAsync(
                "/api/auth/login",
                loginRequest);

        // Assert
        Assert.Equal(
            HttpStatusCode.OK,
            loginResponse.StatusCode);

        AuthenticationResponse? content =
            await loginResponse.Content
                .ReadFromJsonAsync<AuthenticationResponse>();

        Assert.NotNull(content);
        Assert.False(
            string.IsNullOrWhiteSpace(
                content.AccessToken));

        Assert.Equal(
            registerRequest.Email,
            content.User.Email);
    }

    [Fact]
    public async Task Login_WithInvalidPassword_ReturnsUnauthorized()
    {
        // Arrange
        RegisterRequest registerRequest =
            CreateRegisterRequest();

        HttpResponseMessage registerResponse =
            await client.PostAsJsonAsync(
                "/api/auth/register",
                registerRequest);

        Assert.Equal(
            HttpStatusCode.Created,
            registerResponse.StatusCode);

        var loginRequest = new LoginRequest
        {
            Email = registerRequest.Email,
            Password = "WrongPassword123",
        };

        // Act
        HttpResponseMessage loginResponse =
            await client.PostAsJsonAsync(
                "/api/auth/login",
                loginRequest);

        // Assert
        Assert.Equal(
            HttpStatusCode.Unauthorized,
            loginResponse.StatusCode);
    }

    [Fact]
    public async Task GetCurrentUser_WithoutToken_ReturnsUnauthorized()
    {
        // Act
        HttpResponseMessage response =
            await client.GetAsync("/api/auth/me");

        // Assert
        Assert.Equal(
            HttpStatusCode.Unauthorized,
            response.StatusCode);
    }

    [Fact]
    public async Task GetCurrentUser_WithValidToken_ReturnsAuthenticatedUser()
    {
        // Arrange
        RegisterRequest request =
            CreateRegisterRequest();

        HttpResponseMessage registerResponse =
            await client.PostAsJsonAsync(
                "/api/auth/register",
                request);

        AuthenticationResponse? authentication =
            await registerResponse.Content
                .ReadFromJsonAsync<AuthenticationResponse>();

        Assert.NotNull(authentication);

        using var authorizedRequest =
            new HttpRequestMessage(
                HttpMethod.Get,
                "/api/auth/me");

        authorizedRequest.Headers.Authorization =
            new AuthenticationHeaderValue(
                "Bearer",
                authentication.AccessToken);

        // Act
        HttpResponseMessage response =
            await client.SendAsync(authorizedRequest);

        // Assert
        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode);

        UserResponse? user =
            await response.Content
                .ReadFromJsonAsync<UserResponse>();

        Assert.NotNull(user);
        Assert.Equal(
            authentication.User.Id,
            user.Id);

        Assert.Equal(request.Email, user.Email);
        Assert.Equal(request.FirstName, user.FirstName);
        Assert.Equal(request.LastName, user.LastName);
    }

    [Fact]
    public async Task Register_StoresPasswordAsHash()
    {
        // Arrange
        RegisterRequest request =
            CreateRegisterRequest();

        HttpResponseMessage response =
            await client.PostAsJsonAsync(
                "/api/auth/register",
                request);

        Assert.Equal(
            HttpStatusCode.Created,
            response.StatusCode);

        // Act
        using IServiceScope scope =
            factory.Services.CreateScope();

        UserManager<ApplicationUser> userManager =
            scope.ServiceProvider
                .GetRequiredService<
                    UserManager<ApplicationUser>>();

        ApplicationUser? user =
            await userManager.FindByEmailAsync(
                request.Email);

        // Assert
        Assert.NotNull(user);
        Assert.NotNull(user.PasswordHash);
        Assert.NotEqual(
            request.Password,
            user.PasswordHash);

        bool passwordIsValid =
            await userManager.CheckPasswordAsync(
                user,
                request.Password);

        Assert.True(passwordIsValid);
    }

    private static RegisterRequest CreateRegisterRequest()
    {
        string uniqueValue =
            Guid.NewGuid().ToString("N");

        return new RegisterRequest
        {
            FirstName = "Dmitar",
            LastName = "Strbac",
            Email =
                $"dmitar-{uniqueValue}@example.com",
            Password = "Password123",
        };
    }
}
