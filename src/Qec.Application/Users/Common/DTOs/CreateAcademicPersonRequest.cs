
namespace Qec.Application.Users.Common.DTOs;

public record CreateAcademicPersonRequest(
  string EmployeeId,
  string Name,
  string Email,
  string Password,
  string Qualification
);