using EventHub.Api.App.Controllers.Reservations;
using EventHub.Api.App.DTOs.Reservations;

namespace EventHub.Api.App.Routes;

public static class ReservationRoutes
{
    public static void Map(WebApplication app)
    {
        var group = app.MapGroup("/api/reservations");

        group.MapGet("/", (ReservationsController c) => c.GetAll());
        group.MapGet("/{id:guid}", (Guid id, ReservationsController c) => c.GetById(id));

        group.MapPost("/", async (CreateReservationRequest req, ReservationsController c) =>
        {
            var created = await c.Create(req);
            return Results.Created($"/api/reservations/{created.Id}", created);
        }).RequireAuthorization();

        group.MapPost("/{id:guid}/cancel", (Guid id, ReservationsController c) => c.Cancel(id)).RequireAuthorization();
    }
}
