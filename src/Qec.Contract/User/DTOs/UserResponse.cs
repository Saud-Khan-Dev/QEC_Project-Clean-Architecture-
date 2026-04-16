namespace Qec.Contract.User.DTOs;

public record UserResponse(int Id,
    int OrganizationId,
    string Name,
    string Email,
    string Role,
    Gender Gender,
    string PhoneNumber
);