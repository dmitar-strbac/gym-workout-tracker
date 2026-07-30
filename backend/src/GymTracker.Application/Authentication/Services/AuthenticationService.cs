using GymTracker.Application.Authentication.Contracts;
using GymTracker.Application.Authentication.Interfaces;
using GymTracker.Application.Authentication.Models;
using GymTracker.Application.Common.Exceptions;
using GymTracker.Application.Common.Interfaces;

namespace GymTracker.Application.Authentication.Services;

public sealed class AuthenticationService(
    IIdentityService identityService,
    ITokenService tokenService) : IAuthenticationService
{
    public async Task<AuthenticationResponse> RegisterAsync(
        RegisterRequest request,
        CancellationToken cancellationToken = default)
    {
        string normalizedEmail = NormalizeEmail(request.Email);

        IdentityUserInfo? existingUser =
            await identityService.FindByEmailAsync(
                normalizedEmail,
                cancellationToken);

        if (existingUser is not null)
        {
            throw new ConflictException(
                "A user with this email address already exists.");
        }

        IdentityOperationResult creationResult =
            await identityService.CreateAsync(
                request.FirstName.Trim(),
                request.LastName.Trim(),
                normalizedEmail,
                request.Password,
                cancellationToken);

        if (!creationResult.Succeeded)
        {
            throw new RequestValidationException(
                "User registration failed.",
                creationResult.Errors);
        }

        IdentityUserInfo user =
            await identityService.FindByEmailAsync(
                normalizedEmail,
                cancellationToken)
            ?? throw new InvalidOperationException(
                "The registered user could not be retrieved.");

        return CreateAuthResponse(user);
    }

    public async Task<AuthenticationResponse> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken = default)
    {
        string normalizedEmail = NormalizeEmail(request.Email);

        IdentityUserInfo? user =
            await identityService.FindByEmailAsync(
                normalizedEmail,
                cancellationToken);

        if (user is null)
        {
            throw new UnauthorizedException(
                "Invalid email or password.");
        }

        bool passwordIsValid =
            await identityService.CheckPasswordAsync(
                user.Id,
                request.Password,
                cancellationToken);

        if (!passwordIsValid)
        {
            throw new UnauthorizedException(
                "Invalid email or password.");
        }

        return CreateAuthResponse(user);
    }

    public async Task<UserResponse> GetCurrentUserAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        IdentityUserInfo user =
            await identityService.FindByIdAsync(
                userId,
                cancellationToken)
            ?? throw new NotFoundException(
                "The authenticated user could not be found.");

        return MapUser(user);
    }

    private AuthenticationResponse CreateAuthResponse(IdentityUserInfo user)
    {
        AccessToken accessToken =
            tokenService.GenerateAccessToken(user);

        return new AuthenticationResponse(
            accessToken.Value,
            accessToken.ExpiresAtUtc,
            MapUser(user));
    }

    private static UserResponse MapUser(IdentityUserInfo user)
    {
        return new UserResponse(
            user.Id,
            user.FirstName,
            user.LastName,
            user.Email);
    }

    private static string NormalizeEmail(string email)
    {
        return email.Trim().ToLowerInvariant();
    }
}
