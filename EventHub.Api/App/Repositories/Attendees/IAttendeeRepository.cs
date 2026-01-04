using EventHub.Api.App.Domain;

namespace EventHub.Api.App.Repositories.Attendees;

public interface IAttendeeRepository
{
    Task<List<Attendee>> GetAllAsync();
    Task<Attendee?> GetByIdAsync(Guid id);
    Task<Attendee?> GetByEmailAsync(string email);
    Task AddAsync(Attendee attendee);
    Task UpdateAsync(Attendee attendee);
    Task DeleteAsync(Attendee attendee);
    Task<bool> HasReservationsAsync(Guid attendeeId);
}
