namespace EventHub.Api.App.DTOs.Venues;

public record CreateVenueRequest(string Name, int Capacity);
public record UpdateVenueRequest(string Name, int Capacity);
public record VenueResponse(Guid Id, string Name, int Capacity);
