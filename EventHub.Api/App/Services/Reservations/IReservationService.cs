using EventHub.Api.App.DTOs.Reservations;

namespace EventHub.Api.App.Services.Reservations;

public interface IReservationService
{
    Task<List<ReservationResponse>> GetAllAsync();
    Task<ReservationResponse> GetByIdAsync(Guid id);
    Task<ReservationResponse> CreateAsync(CreateReservationRequest req);
    Task<ReservationResponse> CancelAsync(Guid id);
}
