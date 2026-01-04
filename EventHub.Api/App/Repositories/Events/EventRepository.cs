using EventHub.Api.App.Data;
using EventHub.Api.App.Domain;
using Microsoft.EntityFrameworkCore;

namespace EventHub.Api.App.Repositories.Events;

public class EventRepository : IEventRepository
{
    private readonly AppDbContext _db;
    public EventRepository(AppDbContext db) => _db = db;

    public Task<List<Event>> GetAllWithVenueAsync() =>
        _db.Events
            .Include(e => e.Venue)
            .AsNoTracking()
            .OrderBy(e => e.StartAt)
            .ToListAsync();

    public Task<Event?> GetByIdWithVenueAsync(Guid id) =>
        _db.Events.Include(e => e.Venue).FirstOrDefaultAsync(e => e.Id == id);

    public Task<Event?> GetByIdAsync(Guid id) =>
        _db.Events.FirstOrDefaultAsync(e => e.Id == id);

    public async Task AddAsync(Event ev)
    {
        _db.Events.Add(ev);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Event ev)
    {
        _db.Events.Update(ev);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(Event ev)
    {
        _db.Events.Remove(ev);
        await _db.SaveChangesAsync();
    }

    public Task<int> GetReservedActiveCountAsync(Guid eventId) =>
        _db.Reservations
            .Where(r => r.EventId == eventId && r.Status == ReservationStatus.Active)
            .SumAsync(r => r.Quantity);
}
