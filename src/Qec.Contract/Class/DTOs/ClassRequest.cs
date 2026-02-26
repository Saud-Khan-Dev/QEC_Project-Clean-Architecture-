namespace Qec.Contract.Class.DTOs;

public record ClassRequest(
  int OrganizationId,
  int CreatedById,
  string ClassName
);