namespace Qec.Application.Organization.DTOs;

public record OrganizationResponseDto(
  int Id,
  string Name,
  string Code,
  string Description
);