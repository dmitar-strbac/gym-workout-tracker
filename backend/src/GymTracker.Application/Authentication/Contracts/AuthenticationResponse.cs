namespace GymTracker.Application.Authentication.Contracts;

public sealed record AuthenticationResponse(
    string AccessToken,
    DateTime ExpiresAtUtc,
    UserResponse User);
