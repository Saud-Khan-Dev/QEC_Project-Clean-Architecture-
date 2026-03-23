
namespace Qec.Application.Users.Common.DTOs;

public record UserResponse(
  int Id,
  int OrganizationId,
  string Name,
  string Email,
  string Role
  // string Token
);