using System.Text.RegularExpressions;
using EventHub.Api.App.Common;
using EventHub.Api.App.DTOs.Attendees;
using EventHub.Api.App.Domain;
using EventHub.Api.App.Repositories.Attendees;

namespace EventHub.Api.App.Services.Attendees;

public class AttendeeService : IAttendeeService
{
    private static readonly Regex EmailRegex =
        new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);

    private readonly IAttendeeRepository _repo;
    public AttendeeService(IAttendeeRepository repo) => _repo = repo;

    public async Task<List<AttendeeResponse>> GetAllAsync()
        => (await _repo.GetAllAsync()).Select(ToDto).ToList();

    public async Task<AttendeeResponse> GetByIdAsync(Guid id)
    {
        var a = await _repo.GetByIdAsync(id)
            ?? throw AppException.NotFound("ATTENDEE_NOT_FOUND", "Attendee not found.");
        return ToDto(a);
    }

    public async Task<AttendeeResponse> CreateAsync(CreateAttendeeRequest req)
    {
        Validate(req.FullName, req.Email);

        var existing = await _repo.GetByEmailAsync(req.Email.Trim());
        if (existing != null)
            throw AppException.Conflict("ATTENDEE_EMAIL_EXISTS", "Email already exists.");

        var a = new Attendee { FullName = req.FullName.Trim(), Email = req.Email.Trim() };
        await _repo.AddAsync(a);
        return ToDto(a);
    }

    public async Task<AttendeeResponse> UpdateAsync(Guid id, UpdateAttendeeRequest req)
    {
        Validate(req.FullName, req.Email);

        var a = await _repo.GetByIdAsync(id)
            ?? throw AppException.NotFound("ATTENDEE_NOT_FOUND", "Attendee not found.");

        var email = req.Email.Trim();
        var existing = await _repo.GetByEmailAsync(email);
        if (existing != null && existing.Id != id)
            throw AppException.Conflict("ATTENDEE_EMAIL_EXISTS", "Email already exists.");

        a.FullName = req.FullName.Trim();
        a.Email = email;

        await _repo.UpdateAsync(a);
        return ToDto(a);
    }

    public async Task DeleteAsync(Guid id)
    {
        var a = await _repo.GetByIdAsync(id)
            ?? throw AppException.NotFound("ATTENDEE_NOT_FOUND", "Attendee not found.");

        if (await _repo.HasReservationsAsync(id))
            throw AppException.Conflict("ATTENDEE_HAS_RESERVATIONS", "Cannot delete attendee with reservations.");

        await _repo.DeleteAsync(a);
    }

    private static void Validate(string fullName, string email)
    {
        if (string.IsNullOrWhiteSpace(fullName))
            throw AppException.BadRequest("ATTENDEE_NAME_REQUIRED", "Full name is required.");

        if (string.IsNullOrWhiteSpace(email) || !EmailRegex.IsMatch(email.Trim()))
            throw AppException.BadRequest("ATTENDEE_EMAIL_INVALID", "Email is invalid.");
    }

    private static AttendeeResponse ToDto(Attendee a) => new(a.Id, a.FullName, a.Email);
}
