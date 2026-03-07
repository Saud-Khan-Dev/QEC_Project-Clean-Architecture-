namespace Qec.Application.Users.Student.DTOs;

public record RequestForClassDto(
  int OrganizationId,
  int ClassId,
  int StudentId,
  string StudentName
);