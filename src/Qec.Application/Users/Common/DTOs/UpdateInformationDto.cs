using Qec.Domain.Enums.Roles;

public record UpdateUserDataDto(
    string Name,
    string Email,
    Role Role,
    string? NewPassword,
Gender Gender,
string PhoneNumber
);