
namespace Qec.Application.Users.Common.DTOs;

public record AuthResponseDto(
  int Id,
  int OrganizationId,
  string Name,
  string Email,
  string Role,
  string Token
);