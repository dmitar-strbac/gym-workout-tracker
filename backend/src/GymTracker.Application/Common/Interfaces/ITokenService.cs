using GymTracker.Application.Authentication.Models;

namespace GymTracker.Application.Common.Interfaces;

public interface ITokenService
{
    AccessToken GenerateAccessToken(IdentityUserInfo user);
}
