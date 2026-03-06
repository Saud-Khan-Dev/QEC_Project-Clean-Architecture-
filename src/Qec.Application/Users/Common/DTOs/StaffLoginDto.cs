namespace Qec.Application.Users.Common.DTOs;

public record StaffLoginDto(
    int OrganizationId,
    string EmployeeId,
    string Email,
    string Password
    );