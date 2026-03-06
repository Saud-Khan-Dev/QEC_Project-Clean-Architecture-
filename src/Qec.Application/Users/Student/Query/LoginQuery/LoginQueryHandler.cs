using MediatR;
using Qec.Application.Common.Result;
using Qec.Application.Users.Common.DTOs;
using Qec.Domain.Enums.Roles;
using Qec.Domain.Repository.IOrganizationRepository;
using Qec.Domain.Repository.IUserRepository;

namespace Qec.Application.Users.Student.Query.LoginQuery;

public class LoginQueryHandler(IOrganizationRepository organizationRepository, IUserRepository userRepository) : IRequestHandler<LoginQuery, Result<UserResponse>>
{
  public async Task<Result<UserResponse>> Handle(LoginQuery request, CancellationToken cancellationToken)
  {
    var organization = await organizationRepository.GetOrganizationById(request.Dto.OrganizationId);
    if (organization == null)
    {
      return Result<UserResponse>.Error("No organization found");
    }


    //Verify Password then
    var user = await userRepository.GetStudentByEmail(request.Dto.OrganizationId, request.Dto.Email);
    if (user == null || user.Student == null)
    {
      return Result<UserResponse>.Error("No user found");
    }

    if (request.Dto.Password != user.PasswordHash)
    {
      return Result<UserResponse>.Error("Invalid credentials");
    }

    var result = new UserResponse(
      user.Student.Id,
      user.OrganizationId,
      user.Name,
      user.Email,
      Role.Student.ToString()

      );
    return Result<UserResponse>.Ok(result);
  }
}