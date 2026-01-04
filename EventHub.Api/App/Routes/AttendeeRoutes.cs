using EventHub.Api.App.Controllers.Attendees;
using EventHub.Api.App.DTOs.Attendees;

namespace EventHub.Api.App.Routes;

public static class AttendeeRoutes
{
    public static void Map(WebApplication app)
    {
        var group = app.MapGroup("/api/attendees");

        group.MapGet("/", (AttendeesController c) => c.GetAll());
        group.MapGet("/{id:guid}", (Guid id, AttendeesController c) => c.GetById(id));

        group.MapPost("/", async (CreateAttendeeRequest req, AttendeesController c) =>
        {
            var created = await c.Create(req);
            return Results.Created($"/api/attendees/{created.Id}", created);
        });

        group.MapPut("/{id:guid}", (Guid id, UpdateAttendeeRequest req, AttendeesController c) => c.Update(id, req));

        group.MapDelete("/{id:guid}", async (Guid id, AttendeesController c) =>
        {
            await c.Delete(id);
            return Results.NoContent();
        });
    }
}
