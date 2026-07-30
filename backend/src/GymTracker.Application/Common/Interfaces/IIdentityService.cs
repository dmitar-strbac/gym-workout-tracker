using GymTracker.Application.Authentication.Models;

namespace GymTracker.Application.Common.Interfaces;

public interface IIdentityService
{
    Task<IdentityUserInfo?> FindByEmailAsync(
        string email,
        CancellationToken cancellationToken = default);

    Task<IdentityUserInfo?> FindByIdAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

    Task<IdentityOperationResult> CreateAsync(
        string firstName,
        string lastName,
        string email,
        string password,
        CancellationToken cancellationToken = default);

    Task<bool> CheckPasswordAsync(
        Guid userId,
        string password,
        CancellationToken cancellationToken = default);
}
