using EventHub.Api.App.DTOs.Venues;
using EventHub.Api.App.Services.Venues;

namespace EventHub.Api.App.Controllers.Venues;

public class VenuesController
{
    private readonly IVenueService _service;
    public VenuesController(IVenueService service) => _service = service;

    public Task<List<VenueResponse>> GetAll() => _service.GetAllAsync();
    public Task<VenueResponse> GetById(Guid id) => _service.GetByIdAsync(id);
    public Task<VenueResponse> Create(CreateVenueRequest req) => _service.CreateAsync(req);
    public Task<VenueResponse> Update(Guid id, UpdateVenueRequest req) => _service.UpdateAsync(id, req);
    public Task Delete(Guid id) => _service.DeleteAsync(id);
}
