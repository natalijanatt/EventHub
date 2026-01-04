using EventHub.Api.App.Controllers.Events;
using EventHub.Api.App.DTOs.Events;

namespace EventHub.Api.App.Routes;

public static class EventRoutes
{
    public static void Map(WebApplication app)
    {
        var group = app.MapGroup("/api/events");

        group.MapGet("/", (EventsController c) => c.GetAll());
        group.MapGet("/{id:guid}", (Guid id, EventsController c) => c.GetById(id));
        group.MapGet("/{id:guid}/availability", (Guid id, EventsController c) => c.Availability(id));

        group.MapPost("/", async (CreateEventRequest req, EventsController c) =>
        {
            var created = await c.Create(req);
            return Results.Created($"/api/events/{created.Id}", created);
        });

        group.MapPut("/{id:guid}", (Guid id, UpdateEventRequest req, EventsController c) => c.Update(id, req));

        group.MapDelete("/{id:guid}", async (Guid id, EventsController c) =>
        {
            await c.Delete(id);
            return Results.NoContent();
        });
    }
}
