namespace GymTracker.Application.Authentication.Contracts;

public sealed record UserResponse(
    Guid Id,
    string FirstName,
    string LastName,
    string Email);
