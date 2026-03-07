namespace Qec.Contract.ClassRequest.DTOs;

public record RequestForClassRequest(
  int OrganizationId,
  int ClassId,
  int StudentId,
  string StudentName
);