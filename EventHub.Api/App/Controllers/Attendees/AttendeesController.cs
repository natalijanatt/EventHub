using EventHub.Api.App.DTOs.Attendees;
using EventHub.Api.App.Services.Attendees;

namespace EventHub.Api.App.Controllers.Attendees;

public class AttendeesController
{
    private readonly IAttendeeService _service;
    public AttendeesController(IAttendeeService service) => _service = service;

    public Task<List<AttendeeResponse>> GetAll() => _service.GetAllAsync();
    public Task<AttendeeResponse> GetById(Guid id) => _service.GetByIdAsync(id);
    public Task<AttendeeResponse> Create(CreateAttendeeRequest req) => _service.CreateAsync(req);
    public Task<AttendeeResponse> Update(Guid id, UpdateAttendeeRequest req) => _service.UpdateAsync(id, req);
    public Task Delete(Guid id) => _service.DeleteAsync(id);
}
