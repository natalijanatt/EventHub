using EventHub.Api.App.Data;
using EventHub.Api.App.Domain;
using Microsoft.EntityFrameworkCore;

namespace EventHub.Api.App.Repositories.Reservations;

public class ReservationRepository : IReservationRepository
{
    private readonly AppDbContext _db;
    public ReservationRepository(AppDbContext db) => _db = db;

    public Task<List<Reservation>> GetAllWithDetailsAsync() =>
        _db.Reservations
            .Include(r => r.Event)
            .Include(r => r.Attendee)
            .AsNoTracking()
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();

    public Task<Reservation?> GetByIdWithDetailsAsync(Guid id) =>
        _db.Reservations
            .Include(r => r.Event)
            .Include(r => r.Attendee)
            .FirstOrDefaultAsync(r => r.Id == id);

    public async Task AddAsync(Reservation reservation)
    {
        _db.Reservations.Add(reservation);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Reservation reservation)
    {
        _db.Reservations.Update(reservation);
        await _db.SaveChangesAsync();
    }

    public Task<bool> ExistsActiveAsync(Guid eventId, Guid attendeeId) =>
        _db.Reservations.AnyAsync(r =>
            r.EventId == eventId &&
            r.AttendeeId == attendeeId &&
            r.Status == ReservationStatus.Active);
}
