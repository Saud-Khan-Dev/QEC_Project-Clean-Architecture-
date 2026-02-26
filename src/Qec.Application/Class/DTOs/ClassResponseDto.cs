namespace Qec.Application.Class.DTOs;

public record ClassResponseDto(
  int Id,
  int OrganizationId,
  int CreatedById,
  string ClassName
);