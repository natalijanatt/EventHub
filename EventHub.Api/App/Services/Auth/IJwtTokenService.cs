using EventHub.Api.App.Domain;

namespace EventHub.Api.App.Services.Auth;

public interface IJwtTokenService
{
    (string token, int expiresInSeconds) CreateToken(AppUser user);
}
