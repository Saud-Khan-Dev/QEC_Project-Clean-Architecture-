
namespace Qec.Application.Users.Common.DTOs;

public record UserResponseDto(
  int Id,
  int OrganizationId,
  string Name,
  string Email,
  string Role,
  string PhoneNumber,
  string Gender,
  string Token
);