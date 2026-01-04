using EventHub.Api.App.DTOs.Attendees;

namespace EventHub.Api.App.Services.Attendees;

public interface IAttendeeService
{
    Task<List<AttendeeResponse>> GetAllAsync();
    Task<AttendeeResponse> GetByIdAsync(Guid id);
    Task<AttendeeResponse> CreateAsync(CreateAttendeeRequest req);
    Task<AttendeeResponse> UpdateAsync(Guid id, UpdateAttendeeRequest req);
    Task DeleteAsync(Guid id);
}
