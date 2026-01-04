using EventHub.Api.App.Data;
using EventHub.Api.App.Domain;
using Microsoft.EntityFrameworkCore;

namespace EventHub.Api.App.Repositories.Venues;

public class VenueRepository : IVenueRepository
{
    private readonly AppDbContext _db;
    public VenueRepository(AppDbContext db) => _db = db;

    public Task<List<Venue>> GetAllAsync() =>
        _db.Venues.AsNoTracking().OrderBy(v => v.Name).ToListAsync();

    public Task<Venue?> GetByIdAsync(Guid id) =>
        _db.Venues.FirstOrDefaultAsync(v => v.Id == id);

    public async Task AddAsync(Venue venue)
    {
        _db.Venues.Add(venue);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Venue venue)
    {
        _db.Venues.Update(venue);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(Venue venue)
    {
        _db.Venues.Remove(venue);
        await _db.SaveChangesAsync();
    }

    public Task<bool> HasEventsAsync(Guid venueId) =>
        _db.Events.AnyAsync(e => e.VenueId == venueId);
}
