using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using GymTracker.Application.Common.Exceptions;

namespace GymTracker.Api.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static Guid GetRequiredUserId(
        this ClaimsPrincipal principal)
    {
        string? userIdValue =
            principal.FindFirstValue(
                JwtRegisteredClaimNames.Sub)
            ?? principal.FindFirstValue(
                ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(userIdValue, out Guid userId))
        {
            throw new UnauthorizedException(
                "The access token does not contain a valid user identifier.");
        }

        return userId;
    }
}
