namespace EventHub.Api.App.DTOs.Auth;

public record RegisterRequest(string FullName, string Email, string Password);
public record LoginRequest(string Email, string Password);

public record AuthResponse(string AccessToken, int ExpiresInSeconds);

public record MeResponse(Guid Id, string FullName, string Email);
