namespace EventHub.Api.App.Domain;

public class Event
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Title { get; set; } = string.Empty;

    public DateTime StartAt { get; set; }
    public DateTime EndAt { get; set; }

    public int TotalTickets { get; set; }

    public Guid VenueId { get; set; }
    public Venue? Venue { get; set; }

    public List<Reservation> Reservations { get; set; } = new();
}
