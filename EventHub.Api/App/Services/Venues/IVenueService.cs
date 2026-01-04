using EventHub.Api.App.DTOs.Venues;

namespace EventHub.Api.App.Services.Venues;

public interface IVenueService
{
    Task<List<VenueResponse>> GetAllAsync();
    Task<VenueResponse> GetByIdAsync(Guid id);
    Task<VenueResponse> CreateAsync(CreateVenueRequest req);
    Task<VenueResponse> UpdateAsync(Guid id, UpdateVenueRequest req);
    Task DeleteAsync(Guid id);
}
