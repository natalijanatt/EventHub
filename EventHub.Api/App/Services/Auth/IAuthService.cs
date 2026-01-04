using EventHub.Api.App.DTOs.Auth;

namespace EventHub.Api.App.Services.Auth;

public interface IAuthService
{
    Task<AuthResponse> RegisterAsync(RegisterRequest req);
    Task<AuthResponse> LoginAsync(LoginRequest req);
    Task<MeResponse> MeAsync(Guid userId);
}
