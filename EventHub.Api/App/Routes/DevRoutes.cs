using EventHub.Api.App.Data;
using EventHub.Api.App.Domain;
using Microsoft.EntityFrameworkCore;

namespace EventHub.Api.App.Routes;

public static class DevRoutes
{
    public static void Map(WebApplication app)
    {
        var group = app.MapGroup("/api/dev");

        group.MapPost("/seed", async (AppDbContext db) =>
        {
            await Seed(db);
            return Results.Ok(new { success = true });
        })
        .ExcludeFromDescription();

        group.MapPost("/reset", async (AppDbContext db) =>
        {
            await Reset(db);
            await Seed(db);
            return Results.Ok(new { success = true });
        })
        .ExcludeFromDescription();
    }

    private static async Task Reset(AppDbContext db)
    {
        // Brisanje redom zbog FK restrikcija
        db.Reservations.RemoveRange(db.Reservations);
        db.Events.RemoveRange(db.Events);
        db.Attendees.RemoveRange(db.Attendees);
        db.Venues.RemoveRange(db.Venues);
        await db.SaveChangesAsync();
    }

    private static async Task Seed(AppDbContext db)
    {
        if (await db.Venues.AnyAsync()) return;

        var v1 = new Venue { Name = "Main Hall", Capacity = 100 };
        var v2 = new Venue { Name = "Small Stage", Capacity = 30 };

        var e1 = new Event
        {
            Title = "Tech Meetup",
            StartAt = DateTime.UtcNow.AddDays(7),
            EndAt = DateTime.UtcNow.AddDays(7).AddHours(2),
            TotalTickets = 80,
            Venue = v1
        };

        var e2 = new Event
        {
            Title = "Indie Concert",
            StartAt = DateTime.UtcNow.AddDays(10),
            EndAt = DateTime.UtcNow.AddDays(10).AddHours(3),
            TotalTickets = 30,
            Venue = v2
        };

        var a1 = new Attendee { FullName = "Ana Petrovic", Email = "ana@example.com" };
        var a2 = new Attendee { FullName = "Marko Jovanovic", Email = "marko@example.com" };

        var r1 = new Reservation { Event = e1, Attendee = a1, Quantity = 2, Status = ReservationStatus.Active };
        var r2 = new Reservation { Event = e2, Attendee = a2, Quantity = 1, Status = ReservationStatus.Active };

        db.AddRange(v1, v2, e1, e2, a1, a2, r1, r2);
        await db.SaveChangesAsync();
    }
}
