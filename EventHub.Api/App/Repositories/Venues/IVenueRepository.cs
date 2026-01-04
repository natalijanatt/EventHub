using EventHub.Api.App.Domain;

namespace EventHub.Api.App.Repositories.Venues;

public interface IVenueRepository
{
    Task<List<Venue>> GetAllAsync();
    Task<Venue?> GetByIdAsync(Guid id);
    Task AddAsync(Venue venue);
    Task UpdateAsync(Venue venue);
    Task DeleteAsync(Venue venue);
    Task<bool> HasEventsAsync(Guid venueId);
}
