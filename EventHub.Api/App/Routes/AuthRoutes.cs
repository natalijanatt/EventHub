using System.Security.Claims;
using EventHub.Api.App.Controllers.Auth;
using EventHub.Api.App.DTOs.Auth;
using Microsoft.AspNetCore.Authorization;

namespace EventHub.Api.App.Routes;

public static class AuthRoutes
{
    public static void Map(WebApplication app)
    {
        var group = app.MapGroup("/api/auth");

        group.MapPost("/register", async (RegisterRequest req, AuthController c) =>
        {
            var res = await c.Register(req);
            return Results.Ok(res);
        });

        group.MapPost("/login", async (LoginRequest req, AuthController c) =>
        {
            var res = await c.Login(req);
            return Results.Ok(res);
        });

        group.MapGet("/me", [Authorize] async (ClaimsPrincipal user, AuthController c) =>
        {
            var sub = user.FindFirstValue(ClaimTypes.NameIdentifier)
                      ?? user.FindFirstValue("sub");

            if (string.IsNullOrWhiteSpace(sub) || !Guid.TryParse(sub, out var userId))
                return Results.Unauthorized();

            var me = await c.Me(userId);
            return Results.Ok(me);
        });
    }
}
