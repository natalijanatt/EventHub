using EventHub.Api.App.DTOs.Auth;
using EventHub.Api.App.Services.Auth;

namespace EventHub.Api.App.Controllers.Auth;

public class AuthController
{
    private readonly IAuthService _service;
    public AuthController(IAuthService service) => _service = service;

    public Task<AuthResponse> Register(RegisterRequest req) => _service.RegisterAsync(req);
    public Task<AuthResponse> Login(LoginRequest req) => _service.LoginAsync(req);
    public Task<MeResponse> Me(Guid userId) => _service.MeAsync(userId);
}
