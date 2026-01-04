using EventHub.Api.App.Domain;

namespace EventHub.Api.App.Repositories.Reservations;

public interface IReservationRepository
{
    Task<List<Reservation>> GetAllWithDetailsAsync();
    Task<Reservation?> GetByIdWithDetailsAsync(Guid id);
    Task AddAsync(Reservation reservation);
    Task UpdateAsync(Reservation reservation);

    Task<bool> ExistsActiveAsync(Guid eventId, Guid attendeeId);
}
