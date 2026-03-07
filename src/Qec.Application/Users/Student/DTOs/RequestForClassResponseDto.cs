namespace Qec.Application.Users.Student.DTOs;

public record RequestForClassResponseDto(
  int Id,
  int OrganizationId,
  int ClassId,
  int StudentId,
  string StudentName
);