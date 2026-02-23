
namespace Qec.Contract.User.DTOs;

public record RegisterAcedamicPersonRequest
(
  string EmployeeId,
  string Name,
  string Email,
  string Password,
  string Qualification
);