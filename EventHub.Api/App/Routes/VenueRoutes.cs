using EventHub.Api.App.Controllers.Venues;
using EventHub.Api.App.DTOs.Venues;

namespace EventHub.Api.App.Routes;

public static class VenueRoutes
{
    public static void Map(WebApplication app)
    {
        var group = app.MapGroup("/api/venues");

        group.MapGet("/", (VenuesController c) => c.GetAll());
        group.MapGet("/{id:guid}", (Guid id, VenuesController c) => c.GetById(id));

        group.MapPost("/", async (CreateVenueRequest req, VenuesController c) =>
        {
            var created = await c.Create(req);
            return Results.Created($"/api/venues/{created.Id}", created);
        });

        group.MapPut("/{id:guid}", (Guid id, UpdateVenueRequest req, VenuesController c) => c.Update(id, req));

        group.MapDelete("/{id:guid}", async (Guid id, VenuesController c) =>
        {
            await c.Delete(id);
            return Results.NoContent();
        });
    }
}
