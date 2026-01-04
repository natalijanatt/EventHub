namespace EventHub.Api.App.DTOs.Attendees;

public record CreateAttendeeRequest(string FullName, string Email);
public record UpdateAttendeeRequest(string FullName, string Email);
public record AttendeeResponse(Guid Id, string FullName, string Email);
