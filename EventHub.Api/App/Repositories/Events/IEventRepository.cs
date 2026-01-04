using EventHub.Api.App.Domain;

namespace EventHub.Api.App.Repositories.Events;

public interface IEventRepository
{
    Task<List<Event>> GetAllWithVenueAsync();
    Task<Event?> GetByIdWithVenueAsync(Guid id);
    Task<Event?> GetByIdAsync(Guid id);
    Task AddAsync(Event ev);
    Task UpdateAsync(Event ev);
    Task DeleteAsync(Event ev);

    Task<int> GetReservedActiveCountAsync(Guid eventId);
}
