using Qec.Domain.Enums.Roles;

public record UpdateUserDataRequest(
    int UserId,
    int OrganizationId,
    UserData UserData
);

public record UserData(
    string Name,
    string Email,
    Role Role,
    string? NewPassword,
    Gender Gender,
    string PhoneNumber
);