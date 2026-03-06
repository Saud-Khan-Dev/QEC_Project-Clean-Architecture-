
namespace Qec.Contract.User.DTOs;

public record StaffLoginRequest(
    int OrganizationId,
    string EmployeeId,
    string Email,
    string Password
);