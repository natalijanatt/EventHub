namespace EventHub.Api.App.Domain;

public class Venue
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public int Capacity { get; set; }

    public List<Event> Events { get; set; } = new();
}
