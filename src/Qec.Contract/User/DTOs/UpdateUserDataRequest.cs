using Qec.Domain.Enums.Roles;

public record UpdateUserDataRequest(
    string Name,
    string Email,
    string? NewPassword,
    string PhoneNumber
);
