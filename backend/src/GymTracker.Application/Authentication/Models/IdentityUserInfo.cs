namespace GymTracker.Application.Authentication.Models;

public sealed record IdentityUserInfo(
    Guid Id,
    string FirstName,
    string LastName,
    string Email);
