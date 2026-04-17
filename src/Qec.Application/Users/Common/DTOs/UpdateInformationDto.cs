using Qec.Domain.Enums.Roles;

public record UpdateUserDataDto(
    string Name,
    string Email,
    string? NewPassword,
    string PhoneNumber
);