using EventHub.Api.App.Common;
using EventHub.Api.App.DTOs.Venues;
using EventHub.Api.App.Domain;
using EventHub.Api.App.Repositories.Venues;

namespace EventHub.Api.App.Services.Venues;

public class VenueService : IVenueService
{
    private readonly IVenueRepository _repo;
    public VenueService(IVenueRepository repo) => _repo = repo;

    public async Task<List<VenueResponse>> GetAllAsync()
        => (await _repo.GetAllAsync()).Select(ToDto).ToList();

    public async Task<VenueResponse> GetByIdAsync(Guid id)
    {
        var venue = await _repo.GetByIdAsync(id)
            ?? throw AppException.NotFound("VENUE_NOT_FOUND", "Venue not found.");
        return ToDto(venue);
    }

    public async Task<VenueResponse> CreateAsync(CreateVenueRequest req)
    {
        Validate(req.Name, req.Capacity);

        var venue = new Venue { Name = req.Name.Trim(), Capacity = req.Capacity };
        await _repo.AddAsync(venue);
        return ToDto(venue);
    }

    public async Task<VenueResponse> UpdateAsync(Guid id, UpdateVenueRequest req)
    {
        Validate(req.Name, req.Capacity);

        var venue = await _repo.GetByIdAsync(id)
            ?? throw AppException.NotFound("VENUE_NOT_FOUND", "Venue not found.");

        venue.Name = req.Name.Trim();
        venue.Capacity = req.Capacity;

        await _repo.UpdateAsync(venue);
        return ToDto(venue);
    }

    public async Task DeleteAsync(Guid id)
    {
        var venue = await _repo.GetByIdAsync(id)
            ?? throw AppException.NotFound("VENUE_NOT_FOUND", "Venue not found.");

        if (await _repo.HasEventsAsync(id))
            throw AppException.Conflict("VENUE_HAS_EVENTS", "Cannot delete venue that has events.");

        await _repo.DeleteAsync(venue);
    }

    private static void Validate(string name, int capacity)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw AppException.BadRequest("VENUE_NAME_REQUIRED", "Venue name is required.");
        if (capacity <= 0)
            throw AppException.BadRequest("VENUE_CAPACITY_INVALID", "Capacity must be greater than 0.");
    }

    private static VenueResponse ToDto(Venue v) => new(v.Id, v.Name, v.Capacity);
}
