using EventHub.Api.App.Common;
using EventHub.Api.App.DTOs.Events;
using EventHub.Api.App.Domain;
using EventHub.Api.App.Repositories.Events;
using EventHub.Api.App.Repositories.Venues;

namespace EventHub.Api.App.Services.Events;

public class EventService : IEventService
{
    private readonly IEventRepository _events;
    private readonly IVenueRepository _venues;

    public EventService(IEventRepository events, IVenueRepository venues)
    {
        _events = events;
        _venues = venues;
    }

    public async Task<List<EventResponse>> GetAllAsync()
        => (await _events.GetAllWithVenueAsync()).Select(ToDto).ToList();

    public async Task<EventResponse> GetByIdAsync(Guid id)
    {
        var ev = await _events.GetByIdWithVenueAsync(id)
            ?? throw AppException.NotFound("EVENT_NOT_FOUND", "Event not found.");
        return ToDto(ev);
    }

    public async Task<EventResponse> CreateAsync(CreateEventRequest req)
    {
        await Validate(req.Title, req.StartAt, req.EndAt, req.TotalTickets, req.VenueId);

        var ev = new Event
        {
            Title = req.Title.Trim(),
            StartAt = req.StartAt,
            EndAt = req.EndAt,
            TotalTickets = req.TotalTickets,
            VenueId = req.VenueId
        };

        await _events.AddAsync(ev);

        // reload with venue for response
        var created = await _events.GetByIdWithVenueAsync(ev.Id)
            ?? throw new Exception("Created event missing.");
        return ToDto(created);
    }

    public async Task<EventResponse> UpdateAsync(Guid id, UpdateEventRequest req)
    {
        await Validate(req.Title, req.StartAt, req.EndAt, req.TotalTickets, req.VenueId);

        var ev = await _events.GetByIdAsync(id)
            ?? throw AppException.NotFound("EVENT_NOT_FOUND", "Event not found.");

        // Ako smanjuješ TotalTickets, proveri da li već ima više rezervisanih
        var reserved = await _events.GetReservedActiveCountAsync(id);
        if (req.TotalTickets < reserved)
            throw AppException.Conflict("EVENT_TICKETS_TOO_LOW", $"Cannot set TotalTickets below already reserved ({reserved}).");

        ev.Title = req.Title.Trim();
        ev.StartAt = req.StartAt;
        ev.EndAt = req.EndAt;
        ev.TotalTickets = req.TotalTickets;
        ev.VenueId = req.VenueId;

        await _events.UpdateAsync(ev);

        var updated = await _events.GetByIdWithVenueAsync(id)
            ?? throw new Exception("Updated event missing.");
        return ToDto(updated);
    }

    public async Task DeleteAsync(Guid id)
    {
        var ev = await _events.GetByIdAsync(id)
            ?? throw AppException.NotFound("EVENT_NOT_FOUND", "Event not found.");

        var reserved = await _events.GetReservedActiveCountAsync(id);
        if (reserved > 0)
            throw AppException.Conflict("EVENT_HAS_ACTIVE_RESERVATIONS", "Cannot delete event with active reservations.");

        await _events.DeleteAsync(ev);
    }

    public async Task<AvailabilityResponse> GetAvailabilityAsync(Guid id)
    {
        var ev = await _events.GetByIdAsync(id)
            ?? throw AppException.NotFound("EVENT_NOT_FOUND", "Event not found.");

        var reserved = await _events.GetReservedActiveCountAsync(id);
        var available = Math.Max(0, ev.TotalTickets - reserved);
        return new AvailabilityResponse(ev.Id, ev.TotalTickets, reserved, available);
    }

    private async Task Validate(string title, DateTime start, DateTime end, int totalTickets, Guid venueId)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw AppException.BadRequest("EVENT_TITLE_REQUIRED", "Title is required.");

        if (end <= start)
            throw AppException.BadRequest("EVENT_TIME_INVALID", "EndAt must be after StartAt.");

        if (totalTickets <= 0)
            throw AppException.BadRequest("EVENT_TICKETS_INVALID", "TotalTickets must be > 0.");

        var venue = await _venues.GetByIdAsync(venueId)
            ?? throw AppException.NotFound("VENUE_NOT_FOUND", "Venue not found.");

        if (totalTickets > venue.Capacity)
            throw AppException.BadRequest("EVENT_TICKETS_OVER_CAPACITY", "TotalTickets cannot exceed venue capacity.");
    }

    private static EventResponse ToDto(Event e) =>
        new(e.Id, e.Title, e.StartAt, e.EndAt, e.TotalTickets, e.VenueId, e.Venue?.Name ?? "");
}
