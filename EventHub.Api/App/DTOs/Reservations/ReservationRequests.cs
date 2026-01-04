using EventHub.Api.App.Domain;

namespace EventHub.Api.App.DTOs.Reservations;

public record CreateReservationRequest(Guid EventId, Guid AttendeeId, int Quantity);

public record ReservationResponse(
    Guid Id,
    Guid EventId,
    string EventTitle,
    Guid AttendeeId,
    string AttendeeEmail,
    int Quantity,
    ReservationStatus Status,
    DateTime CreatedAt,
    DateTime? CancelledAt
);
