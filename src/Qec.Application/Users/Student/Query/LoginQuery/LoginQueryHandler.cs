using MediatR;
using Qec.Application.Common.Interface.Token;
using Qec.Application.Common.Result;
using Qec.Application.Users.Common.DTOs;
using Qec.Domain.Enums.Roles;
using Qec.Domain.Repository.IOrganizationRepository;
using Qec.Domain.Repository.IUserRepository;

namespace Qec.Application.Users.Student.Query.LoginQuery;

public class LoginQueryHandler(IOrganizationRepository organizationRepository, IJwtToken jwtToken, IUserRepository userRepository) : IRequestHandler<LoginQuery, Result<UserResponseDto>>
{
  public async Task<Result<UserResponseDto>> Handle(LoginQuery request, CancellationToken cancellationToken)
  {
    var organization = await organizationRepository.GetOrganizationById(request.Dto.OrganizationId);
    if (organization == null)
    {
      return Result<UserResponseDto>.Error("No organization found");
    }


    //Verify Password then
    var user = await userRepository.GetStudentByEmail(request.Dto.OrganizationId, request.Dto.Email);
    if (user == null || user.Student == null)
    {
      return Result<UserResponseDto>.Error("No user found");
    }

    if (request.Dto.Password != user.PasswordHash)
    {
      return Result<UserResponseDto>.Error("Invalid credentials");
    }

    var token = jwtToken.GenerateToken(
       new GenerateTokenParamter(
        user.Student.Id,
        organization.Id,
        user.Email,
        user.Role
        )
        );

    var result = new UserResponseDto(
      user.Student.Id,
      user.OrganizationId,
      user.Name,
      user.Email,
      Role.Student.ToString(),
      token
      );
    return Result<UserResponseDto>.Ok(result);
  }
}