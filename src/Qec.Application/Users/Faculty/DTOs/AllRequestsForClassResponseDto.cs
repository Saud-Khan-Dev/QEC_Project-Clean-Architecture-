namespace Qec.Application.Users.Faculty.DTOs;

public record AllRequestsForClassResponseDto(
  int Id,
  int StudentId,
  int ClassId,
  string StudentName
);