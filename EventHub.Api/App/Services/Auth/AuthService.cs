using System.Text.RegularExpressions;
using EventHub.Api.App.Common;
using EventHub.Api.App.Domain;
using EventHub.Api.App.DTOs.Auth;
using EventHub.Api.App.Repositories.Users;
using Microsoft.AspNetCore.Identity;

namespace EventHub.Api.App.Services.Auth;

public class AuthService : IAuthService
{
    private static readonly Regex EmailRegex =
        new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);

    private readonly IUserRepository _users;
    private readonly IJwtTokenService _jwt;
    private readonly PasswordHasher<AppUser> _hasher = new();

    public AuthService(IUserRepository users, IJwtTokenService jwt)
    {
        _users = users;
        _jwt = jwt;
    }

    public async Task<AuthResponse> RegisterAsync(RegisterRequest req)
    {
        var fullName = req.FullName?.Trim() ?? "";
        var email = req.Email?.Trim() ?? "";
        var password = req.Password ?? "";

        if (string.IsNullOrWhiteSpace(fullName))
            throw AppException.BadRequest("FULLNAME_REQUIRED", "FullName is required.");

        if (string.IsNullOrWhiteSpace(email) || !EmailRegex.IsMatch(email))
            throw AppException.BadRequest("EMAIL_INVALID", "Email is invalid.");

        if (password.Length < 8)
            throw AppException.BadRequest("PASSWORD_WEAK", "Password must be at least 8 characters.");

        var existing = await _users.GetByEmailAsync(email);
        if (existing != null)
            throw AppException.Conflict("EMAIL_EXISTS", "Email already exists.");

        var user = new AppUser
        {
            FullName = fullName,
            Email = email
        };

        user.PasswordHash = _hasher.HashPassword(user, password);

        await _users.AddAsync(user);

        var (token, exp) = _jwt.CreateToken(user);
        return new AuthResponse(token, exp);
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest req)
    {
        var email = req.Email?.Trim() ?? "";
        var password = req.Password ?? "";

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            throw AppException.BadRequest("CREDENTIALS_REQUIRED", "Email and password are required.");

        var user = await _users.GetByEmailAsync(email);
        if (user == null)
            throw AppException.Conflict("INVALID_CREDENTIALS", "Invalid credentials."); // 409 ili 401, kako hoćeš

        var result = _hasher.VerifyHashedPassword(user, user.PasswordHash, password);
        if (result == PasswordVerificationResult.Failed)
            throw AppException.Conflict("INVALID_CREDENTIALS", "Invalid credentials.");

        var (token, exp) = _jwt.CreateToken(user);
        return new AuthResponse(token, exp);
    }

    public async Task<MeResponse> MeAsync(Guid userId)
    {
        var user = await _users.GetByIdAsync(userId)
            ?? throw AppException.NotFound("USER_NOT_FOUND", "User not found.");

        return new MeResponse(user.Id, user.FullName, user.Email);
    }
}
