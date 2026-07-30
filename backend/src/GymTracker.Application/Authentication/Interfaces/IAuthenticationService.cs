using GymTracker.Application.Authentication.Contracts;

namespace GymTracker.Application.Authentication.Interfaces;

public interface IAuthenticationService
{
    Task<AuthenticationResponse> RegisterAsync(
        RegisterRequest request,
        CancellationToken cancellationToken = default);

    Task<AuthenticationResponse> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken = default);

    Task<UserResponse> GetCurrentUserAsync(
        Guid userId,
        CancellationToken cancellationToken = default);
}
