namespace EventHub.Api.App.DTOs.Events;

public record CreateEventRequest(
    string Title,
    DateTime StartAt,
    DateTime EndAt,
    int TotalTickets,
    Guid VenueId
);

public record UpdateEventRequest(
    string Title,
    DateTime StartAt,
    DateTime EndAt,
    int TotalTickets,
    Guid VenueId
);

public record EventResponse(
    Guid Id,
    string Title,
    DateTime StartAt,
    DateTime EndAt,
    int TotalTickets,
    Guid VenueId,
    string VenueName
);

public record AvailabilityResponse(Guid EventId, int TotalTickets, int ReservedActive, int AvailableTickets);
