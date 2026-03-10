namespace Qec.Application.Users.Student.DTOs;

public record StudentInformantionDto(
    int Id,
    int OrganizationId,
    string Name,
    string Email,
    string Role,
    bool IsActive,
    string? PhoneNumber,
    string? Gender,
    DateTime? DateOfJoining

);


