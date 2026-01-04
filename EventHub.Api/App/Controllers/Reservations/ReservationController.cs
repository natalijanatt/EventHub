using EventHub.Api.App.DTOs.Reservations;
using EventHub.Api.App.Services.Reservations;

namespace EventHub.Api.App.Controllers.Reservations;

public class ReservationsController
{
    private readonly IReservationService _service;
    public ReservationsController(IReservationService service) => _service = service;

    public Task<List<ReservationResponse>> GetAll() => _service.GetAllAsync();
    public Task<ReservationResponse> GetById(Guid id) => _service.GetByIdAsync(id);
    public Task<ReservationResponse> Create(CreateReservationRequest req) => _service.CreateAsync(req);
    public Task<ReservationResponse> Cancel(Guid id) => _service.CancelAsync(id);
}
