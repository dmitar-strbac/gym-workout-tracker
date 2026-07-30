using GymTracker.Application.Authentication.Models;
using GymTracker.Application.Common.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace GymTracker.Infrastructure.Identity;

public sealed class IdentityService(
    UserManager<ApplicationUser> userManager)
    : IIdentityService
{
    public async Task<IdentityUserInfo?> FindByEmailAsync(
        string email,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        ApplicationUser? user =
            await userManager.FindByEmailAsync(email);

        return user is null ? null : MapUser(user);
    }

    public async Task<IdentityUserInfo?> FindByIdAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        ApplicationUser? user =
            await userManager.FindByIdAsync(userId.ToString());

        return user is null ? null : MapUser(user);
    }

    public async Task<IdentityOperationResult> CreateAsync(
        string firstName,
        string lastName,
        string email,
        string password,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var user = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            FirstName = firstName,
            LastName = lastName,
            UserName = email,
            Email = email,
        };

        IdentityResult result =
            await userManager.CreateAsync(user, password);

        if (result.Succeeded)
        {
            return IdentityOperationResult.Success();
        }

        IEnumerable<string> errors =
            result.Errors.Select(error => error.Description);

        return IdentityOperationResult.Failure(errors);
    }

    public async Task<bool> CheckPasswordAsync(
        Guid userId,
        string password,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        ApplicationUser? user =
            await userManager.FindByIdAsync(userId.ToString());

        if (user is null)
        {
            return false;
        }

        return await userManager.CheckPasswordAsync(
            user,
            password);
    }

    private static IdentityUserInfo MapUser(
        ApplicationUser user)
    {
        return new IdentityUserInfo(
            user.Id,
            user.FirstName,
            user.LastName,
            user.Email
                ?? throw new InvalidOperationException(
                    "The user does not have an email address."));
    }
}
