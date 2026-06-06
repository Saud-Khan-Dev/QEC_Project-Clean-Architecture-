using MediatR;
using Qec.Application.Common.Interface.Security;
using Qec.Application.Common.Interface.Token;
using Qec.Application.Common.Result;
using Qec.Application.Users.Common.DTOs;
using Qec.Domain.Enums.Roles;
using Qec.Domain.Repository.IOrganizationRepository;
using Qec.Domain.Repository.IUserRepository;

namespace Qec.Application.Users.Student.Query.LoginQuery;

public class LoginQueryHandler(IOrganizationRepository organizationRepository, IJwtToken jwtToken, IUserRepository userRepository, IPasswordHasher passwordHasher) : IRequestHandler<LoginQuery, Result<AuthResponseDto>>
{
  public async Task<Result<AuthResponseDto>> Handle(LoginQuery request, CancellationToken cancellationToken)
  {
    var organization = await organizationRepository.GetOrganizationById(request.Dto.OrganizationId);
    if (organization == null)
    {
      return Result<AuthResponseDto>.Error("No organization found");
    }

    var user = await userRepository.GetStudentByEmail(request.Dto.OrganizationId, request.Dto.Email);
    if (user == null || user.Student == null)
    {
      return Result<AuthResponseDto>.Error("No user found");
    }
    var isPasswordCorrect = passwordHasher.Verify(request.Dto.Password, user.PasswordHash);
    if (!isPasswordCorrect)
    {
      return Result<AuthResponseDto>.Error("Invalid credentials");
    }

    var token = jwtToken.GenerateToken(user);

    var result = new AuthResponseDto(
      user.Student.Id,
      user.OrganizationId,
      user.Name,
      user.Email,
user.Role.ToString(),
      token
      );
    return Result<AuthResponseDto>.Ok(result);
  }
}