
namespace Qec.Contract.User.DTOs;

public record RegisterAcedamicPersonRequest
(
  string EmployeeId,
  int OrganizationId,
  string Name,
  string Email,
  string Password,
  string Qualification,
  Gender Gender,
  string PhoneNumber
);