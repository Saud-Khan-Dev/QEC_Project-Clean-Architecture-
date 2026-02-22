
namespace Qec.Application.Users.Common.DTOs;

public record UserResponse(
  int Id,
  string Name,
  string Email,
  string Token
);