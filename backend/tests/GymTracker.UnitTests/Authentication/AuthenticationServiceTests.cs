using GymTracker.Application.Authentication.Contracts;
using GymTracker.Application.Authentication.Models;
using GymTracker.Application.Authentication.Services;
using GymTracker.Application.Common.Exceptions;
using GymTracker.Application.Common.Interfaces;
using NSubstitute;

namespace GymTracker.UnitTests.Authentication;

public sealed class AuthenticationServiceTests
{
    private readonly IIdentityService identityService;
    private readonly ITokenService tokenService;
    private readonly AuthenticationService authenticationService;

    public AuthenticationServiceTests()
    {
        identityService = Substitute.For<IIdentityService>();
        tokenService = Substitute.For<ITokenService>();

        authenticationService = new AuthenticationService(
            identityService,
            tokenService);
    }

    [Fact]
    public async Task RegisterAsync_WithValidRequest_ReturnsAuthenticationResponse()
    {
        // Arrange
        var request = new RegisterRequest
        {
            FirstName = " Dmitar ",
            LastName = " Strbac ",
            Email = " DMITAR@EXAMPLE.COM ",
            Password = "Password123",
        };

        var createdUser = new IdentityUserInfo(
            Guid.NewGuid(),
            "Dmitar",
            "Strbac",
            "dmitar@example.com");

        DateTime expiration = DateTime.UtcNow.AddHours(1);

        identityService
            .FindByEmailAsync(
                "dmitar@example.com",
                Arg.Any<CancellationToken>())
            .Returns(
                (IdentityUserInfo?)null,
                createdUser);

        identityService
            .CreateAsync(
                "Dmitar",
                "Strbac",
                "dmitar@example.com",
                request.Password,
                Arg.Any<CancellationToken>())
            .Returns(IdentityOperationResult.Success());

        tokenService
            .GenerateAccessToken(createdUser)
            .Returns(new AccessToken("access-token", expiration));

        // Act
        AuthenticationResponse response =
            await authenticationService.RegisterAsync(request);

        // Assert
        Assert.Equal("access-token", response.AccessToken);
        Assert.Equal(expiration, response.ExpiresAtUtc);
        Assert.Equal(createdUser.Id, response.User.Id);
        Assert.Equal("Dmitar", response.User.FirstName);
        Assert.Equal("Strbac", response.User.LastName);
        Assert.Equal(
            "dmitar@example.com",
            response.User.Email);

        await identityService.Received(1).CreateAsync(
            "Dmitar",
            "Strbac",
            "dmitar@example.com",
            request.Password,
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task RegisterAsync_WhenEmailAlreadyExists_ThrowsConflictException()
    {
        // Arrange
        var request = new RegisterRequest
        {
            FirstName = "Dmitar",
            LastName = "Strbac",
            Email = "dmitar@example.com",
            Password = "Password123",
        };

        var existingUser = new IdentityUserInfo(
            Guid.NewGuid(),
            "Dmitar",
            "Strbac",
            request.Email);

        identityService
            .FindByEmailAsync(
                request.Email,
                Arg.Any<CancellationToken>())
            .Returns(existingUser);

        // Act
        Task Action()
        {
            return authenticationService.RegisterAsync(request);
        }

        // Assert
        ConflictException exception =
            await Assert.ThrowsAsync<ConflictException>(Action);

        Assert.Equal(
            "A user with this email address already exists.",
            exception.Message);

        await identityService.DidNotReceive().CreateAsync(
            Arg.Any<string>(),
            Arg.Any<string>(),
            Arg.Any<string>(),
            Arg.Any<string>(),
            Arg.Any<CancellationToken>());

        tokenService.DidNotReceive()
            .GenerateAccessToken(
                Arg.Any<IdentityUserInfo>());
    }

    [Fact]
    public async Task RegisterAsync_WhenIdentityCreationFails_ThrowsRequestValidationException()
    {
        // Arrange
        var request = new RegisterRequest
        {
            FirstName = "Dmitar",
            LastName = "Strbac",
            Email = "dmitar@example.com",
            Password = "password",
        };

        string[] identityErrors =
        [
            "Passwords must have at least one uppercase character.",
            "Passwords must have at least one digit.",
        ];

        identityService
            .FindByEmailAsync(
                request.Email,
                Arg.Any<CancellationToken>())
            .Returns((IdentityUserInfo?)null);

        identityService
            .CreateAsync(
                request.FirstName,
                request.LastName,
                request.Email,
                request.Password,
                Arg.Any<CancellationToken>())
            .Returns(
                IdentityOperationResult.Failure(identityErrors));

        // Act
        Task Action()
        {
            return authenticationService.RegisterAsync(request);
        }

        // Assert
        RequestValidationException exception =
            await Assert.ThrowsAsync<RequestValidationException>(
                Action);

        Assert.Equal(
            "User registration failed.",
            exception.Message);

        Assert.Equal(identityErrors, exception.Errors);

        tokenService.DidNotReceive()
            .GenerateAccessToken(
                Arg.Any<IdentityUserInfo>());
    }

    [Fact]
    public async Task LoginAsync_WithValidCredentials_ReturnsAuthenticationResponse()
    {
        // Arrange
        var request = new LoginRequest
        {
            Email = " DMITAR@EXAMPLE.COM ",
            Password = "Password123",
        };

        var user = new IdentityUserInfo(
            Guid.NewGuid(),
            "Dmitar",
            "Strbac",
            "dmitar@example.com");

        DateTime expiration = DateTime.UtcNow.AddHours(1);

        identityService
            .FindByEmailAsync(
                "dmitar@example.com",
                Arg.Any<CancellationToken>())
            .Returns(user);

        identityService
            .CheckPasswordAsync(
                user.Id,
                request.Password,
                Arg.Any<CancellationToken>())
            .Returns(true);

        tokenService
            .GenerateAccessToken(user)
            .Returns(
                new AccessToken(
                    "access-token",
                    expiration));

        // Act
        AuthenticationResponse response =
            await authenticationService.LoginAsync(request);

        // Assert
        Assert.Equal("access-token", response.AccessToken);
        Assert.Equal(expiration, response.ExpiresAtUtc);
        Assert.Equal(user.Id, response.User.Id);
        Assert.Equal(user.Email, response.User.Email);
    }

    [Fact]
    public async Task LoginAsync_WhenUserDoesNotExist_ThrowsUnauthorizedException()
    {
        // Arrange
        var request = new LoginRequest
        {
            Email = "missing@example.com",
            Password = "Password123",
        };

        identityService
            .FindByEmailAsync(
                request.Email,
                Arg.Any<CancellationToken>())
            .Returns((IdentityUserInfo?)null);

        // Act
        Task Action()
        {
            return authenticationService.LoginAsync(request);
        }

        // Assert
        UnauthorizedException exception =
            await Assert.ThrowsAsync<UnauthorizedException>(
                Action);

        Assert.Equal(
            "Invalid email or password.",
            exception.Message);

        await identityService.DidNotReceive()
            .CheckPasswordAsync(
                Arg.Any<Guid>(),
                Arg.Any<string>(),
                Arg.Any<CancellationToken>());

        tokenService.DidNotReceive()
            .GenerateAccessToken(
                Arg.Any<IdentityUserInfo>());
    }

    [Fact]
    public async Task LoginAsync_WithInvalidPassword_ThrowsUnauthorizedException()
    {
        // Arrange
        var request = new LoginRequest
        {
            Email = "dmitar@example.com",
            Password = "WrongPassword123",
        };

        var user = new IdentityUserInfo(
            Guid.NewGuid(),
            "Dmitar",
            "Strbac",
            request.Email);

        identityService
            .FindByEmailAsync(
                request.Email,
                Arg.Any<CancellationToken>())
            .Returns(user);

        identityService
            .CheckPasswordAsync(
                user.Id,
                request.Password,
                Arg.Any<CancellationToken>())
            .Returns(false);

        // Act
        Task Action()
        {
            return authenticationService.LoginAsync(request);
        }

        // Assert
        UnauthorizedException exception =
            await Assert.ThrowsAsync<UnauthorizedException>(
                Action);

        Assert.Equal(
            "Invalid email or password.",
            exception.Message);

        tokenService.DidNotReceive()
            .GenerateAccessToken(
                Arg.Any<IdentityUserInfo>());
    }

    [Fact]
    public async Task GetCurrentUserAsync_WhenUserExists_ReturnsUserResponse()
    {
        // Arrange
        Guid userId = Guid.NewGuid();

        var user = new IdentityUserInfo(
            userId,
            "Dmitar",
            "Strbac",
            "dmitar@example.com");

        identityService
            .FindByIdAsync(
                userId,
                Arg.Any<CancellationToken>())
            .Returns(user);

        // Act
        UserResponse response =
            await authenticationService.GetCurrentUserAsync(
                userId);

        // Assert
        Assert.Equal(user.Id, response.Id);
        Assert.Equal(user.FirstName, response.FirstName);
        Assert.Equal(user.LastName, response.LastName);
        Assert.Equal(user.Email, response.Email);
    }

    [Fact]
    public async Task GetCurrentUserAsync_WhenUserDoesNotExist_ThrowsNotFoundException()
    {
        // Arrange
        Guid userId = Guid.NewGuid();

        identityService
            .FindByIdAsync(
                userId,
                Arg.Any<CancellationToken>())
            .Returns((IdentityUserInfo?)null);

        // Act
        Task Action()
        {
            return authenticationService.GetCurrentUserAsync(
                userId);
        }

        // Assert
        NotFoundException exception =
            await Assert.ThrowsAsync<NotFoundException>(
                Action);

        Assert.Equal(
            "The authenticated user could not be found.",
            exception.Message);
    }
}
