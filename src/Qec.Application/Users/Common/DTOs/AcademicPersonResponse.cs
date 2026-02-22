namespace Qec.Application.Users.Common.DTOs;

public record AcademicPersonResponse(
  int Id,
  string Name,
  string Email,
  string Role,
  string EmployeeId,     
  string Qualification,  
  string PhoneNumber,
  string Gender
);