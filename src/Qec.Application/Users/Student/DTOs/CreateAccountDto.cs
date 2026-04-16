namespace Qec.Application.Users.Student.DTOs;

public record CreateAccountDto(
    int OrganizationId,
    string Name,
    string Email,
    string Password,
    Gender Gender,
    string PhoneNumber
    );