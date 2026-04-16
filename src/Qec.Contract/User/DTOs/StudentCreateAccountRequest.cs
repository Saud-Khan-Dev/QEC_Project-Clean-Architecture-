namespace Qec.Contract.User.DTOs;

public record StudentCreateAccountRequest(
    int OrganizationId,
    string Name,
    string Email,
    string Password,

    Gender Gender,
    string PhoneNumber
);