using EventHub.Api.App.DTOs.Events;
using EventHub.Api.App.Services.Events;

namespace EventHub.Api.App.Controllers.Events;

public class EventsController
{
    private readonly IEventService _service;
    public EventsController(IEventService service) => _service = service;

    public Task<List<EventResponse>> GetAll() => _service.GetAllAsync();
    public Task<EventResponse> GetById(Guid id) => _service.GetByIdAsync(id);
    public Task<EventResponse> Create(CreateEventRequest req) => _service.CreateAsync(req);
    public Task<EventResponse> Update(Guid id, UpdateEventRequest req) => _service.UpdateAsync(id, req);
    public Task Delete(Guid id) => _service.DeleteAsync(id);
    public Task<AvailabilityResponse> Availability(Guid id) => _service.GetAvailabilityAsync(id);
}
