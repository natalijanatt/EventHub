using EventHub.Api.App.Common;
using EventHub.Api.App.DTOs.Reservations;
using EventHub.Api.App.Domain;
using EventHub.Api.App.Repositories.Attendees;
using EventHub.Api.App.Repositories.Events;
using EventHub.Api.App.Repositories.Reservations;

namespace EventHub.Api.App.Services.Reservations;

public class ReservationService : IReservationService
{
    private readonly IReservationRepository _reservations;
    private readonly IEventRepository _events;
    private readonly IAttendeeRepository _attendees;

    public ReservationService(
        IReservationRepository reservations,
        IEventRepository events,
        IAttendeeRepository attendees)
    {
        _reservations = reservations;
        _events = events;
        _attendees = attendees;
    }

    public async Task<List<ReservationResponse>> GetAllAsync()
        => (await _reservations.GetAllWithDetailsAsync()).Select(ToDto).ToList();

    public async Task<ReservationResponse> GetByIdAsync(Guid id)
    {
        var r = await _reservations.GetByIdWithDetailsAsync(id)
            ?? throw AppException.NotFound("RESERVATION_NOT_FOUND", "Reservation not found.");
        return ToDto(r);
    }

    public async Task<ReservationResponse> CreateAsync(CreateReservationRequest req)
    {
        if (req.Quantity < 1 || req.Quantity > 10)
            throw AppException.BadRequest("RESERVATION_QTY_INVALID", "Quantity must be between 1 and 10.");

        var ev = await _events.GetByIdAsync(req.EventId)
            ?? throw AppException.NotFound("EVENT_NOT_FOUND", "Event not found.");

        _ = await _attendees.GetByIdAsync(req.AttendeeId)
            ?? throw AppException.NotFound("ATTENDEE_NOT_FOUND", "Attendee not found.");

        // No double ACTIVE reservation
        if (await _reservations.ExistsActiveAsync(req.EventId, req.AttendeeId))
            throw AppException.Conflict("RESERVATION_DUPLICATE_ACTIVE", "Active reservation already exists for this attendee and event.");

        var reserved = await _events.GetReservedActiveCountAsync(req.EventId);
        var available = ev.TotalTickets - reserved;
        if (req.Quantity > available)
            throw AppException.Conflict("EVENT_SOLD_OUT", $"Not enough tickets available. Available: {Math.Max(0, available)}");

        var r = new Reservation
        {
            EventId = req.EventId,
            AttendeeId = req.AttendeeId,
            Quantity = req.Quantity,
            Status = ReservationStatus.Active,
            CreatedAt = DateTime.UtcNow
        };

        await _reservations.AddAsync(r);

        var created = await _reservations.GetByIdWithDetailsAsync(r.Id)
            ?? throw new Exception("Created reservation missing.");
        return ToDto(created);
    }

    public async Task<ReservationResponse> CancelAsync(Guid id)
    {
        var r = await _reservations.GetByIdWithDetailsAsync(id)
            ?? throw AppException.NotFound("RESERVATION_NOT_FOUND", "Reservation not found.");

        if (r.Status == ReservationStatus.Cancelled)
            throw AppException.Conflict("RESERVATION_ALREADY_CANCELLED", "Reservation is already cancelled.");

        r.Status = ReservationStatus.Cancelled;
        r.CancelledAt = DateTime.UtcNow;

        await _reservations.UpdateAsync(r);

        var updated = await _reservations.GetByIdWithDetailsAsync(id)
            ?? throw new Exception("Updated reservation missing.");
        return ToDto(updated);
    }

    private static ReservationResponse ToDto(Reservation r) =>
        new(
            r.Id,
            r.EventId,
            r.Event?.Title ?? "",
            r.AttendeeId,
            r.Attendee?.Email ?? "",
            r.Quantity,
            r.Status,
            r.CreatedAt,
            r.CancelledAt
        );
}
