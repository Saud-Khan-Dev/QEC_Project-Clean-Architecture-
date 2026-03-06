namespace Qec.Contract.User.DTOs;

public record StudentLoginRequest(
    int OrganizationId,
    string Email,
    string Password
);