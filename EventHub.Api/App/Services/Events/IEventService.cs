using EventHub.Api.App.DTOs.Events;

namespace EventHub.Api.App.Services.Events;

public interface IEventService
{
    Task<List<EventResponse>> GetAllAsync();
    Task<EventResponse> GetByIdAsync(Guid id);
    Task<EventResponse> CreateAsync(CreateEventRequest req);
    Task<EventResponse> UpdateAsync(Guid id, UpdateEventRequest req);
    Task DeleteAsync(Guid id);
    Task<AvailabilityResponse> GetAvailabilityAsync(Guid id);
}
