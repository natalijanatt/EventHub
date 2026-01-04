using EventHub.Api.App.Data;
using EventHub.Api.App.Domain;
using Microsoft.EntityFrameworkCore;

namespace EventHub.Api.App.Repositories.Attendees;

public class AttendeeRepository : IAttendeeRepository
{
    private readonly AppDbContext _db;
    public AttendeeRepository(AppDbContext db) => _db = db;

    public Task<List<Attendee>> GetAllAsync() =>
        _db.Attendees.AsNoTracking().OrderBy(a => a.FullName).ToListAsync();

    public Task<Attendee?> GetByIdAsync(Guid id) =>
        _db.Attendees.FirstOrDefaultAsync(a => a.Id == id);

    public Task<Attendee?> GetByEmailAsync(string email) =>
        _db.Attendees.FirstOrDefaultAsync(a => a.Email.ToLower() == email.ToLower());

    public async Task AddAsync(Attendee attendee)
    {
        _db.Attendees.Add(attendee);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Attendee attendee)
    {
        _db.Attendees.Update(attendee);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(Attendee attendee)
    {
        _db.Attendees.Remove(attendee);
        await _db.SaveChangesAsync();
    }

    public Task<bool> HasReservationsAsync(Guid attendeeId) =>
        _db.Reservations.AnyAsync(r => r.AttendeeId == attendeeId);
}
