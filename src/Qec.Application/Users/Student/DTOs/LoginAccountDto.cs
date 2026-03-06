namespace Qec.Application.Users.Student.DTOs;

public record LoginAccountDto(
    int OrganizationId,
    string Email,
    string Password
    );