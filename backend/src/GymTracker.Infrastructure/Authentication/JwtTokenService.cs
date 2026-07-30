using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using GymTracker.Application.Authentication.Models;
using GymTracker.Application.Common.Interfaces;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace GymTracker.Infrastructure.Authentication;

public sealed class JwtTokenService(
    IOptions<JwtOptions> jwtOptions,
    TimeProvider timeProvider) : ITokenService
{
    private readonly JwtOptions options = jwtOptions.Value;

    public AccessToken GenerateAccessToken(
        IdentityUserInfo user)
    {
        DateTime issuedAtUtc =
            timeProvider.GetUtcNow().UtcDateTime;

        DateTime expiresAtUtc =
            issuedAtUtc.AddMinutes(options.ExpirationMinutes);

        Claim[] claims =
        [
            new(
                JwtRegisteredClaimNames.Sub,
                user.Id.ToString()),
            new(
                ClaimTypes.NameIdentifier,
                user.Id.ToString()),
            new(
                JwtRegisteredClaimNames.Email,
                user.Email),
            new(
                ClaimTypes.Email,
                user.Email),
            new(
                ClaimTypes.GivenName,
                user.FirstName),
            new(
                ClaimTypes.Surname,
                user.LastName),
            new(
                JwtRegisteredClaimNames.Jti,
                Guid.NewGuid().ToString()),
        ];

        var securityKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(options.Secret));

        var credentials = new SigningCredentials(
            securityKey,
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: options.Issuer,
            audience: options.Audience,
            claims: claims,
            notBefore: issuedAtUtc,
            expires: expiresAtUtc,
            signingCredentials: credentials);

        string serializedToken =
            new JwtSecurityTokenHandler().WriteToken(token);

        return new AccessToken(
            serializedToken,
            expiresAtUtc);
    }
}
