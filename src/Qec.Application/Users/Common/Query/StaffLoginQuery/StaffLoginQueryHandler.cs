using MediatR;
using Qec.Application.Common.Interface.Security;
using Qec.Application.Common.Interface.Token;
using Qec.Application.Common.Result;
using Qec.Application.Users.Common.DTOs;
using Qec.Domain.Enums.Roles;
using Qec.Domain.Repository.IOrganizationRepository;
using Qec.Domain.Repository.IUserRepository;

namespace Qec.Application.Users.Common.StaffLoginQuery;

public class StaffLoginQueryHandler(IOrganizationRepository organizationRepository, IJwtToken jwtToken, IUserRepository userRepository, IPasswordHasher passwordHasher) : IRequestHandler<StaffLoginQuery, Result<AuthResponseDto>>
{
  public async Task<Result<AuthResponseDto>> Handle(StaffLoginQuery request, CancellationToken cancellationToken)
  {
    var organization = await organizationRepository.GetOrganizationById(request.Dto.OrganizationId);
    if (organization == null)
    {
      return Result<AuthResponseDto>.Error("No organization found");
    }

    var userEmp = await userRepository.GetUserByEmpId(request.Dto.OrganizationId, request.Dto.EmployeeId);
    if (userEmp == null)
    {
      return Result<AuthResponseDto>.Error("User not found");
    }
    var user = await userRepository.GetStaffByEmail(request.Dto.OrganizationId, request.Dto.Email);
    if (user == null)
    {
      return Result<AuthResponseDto>.Error("User not found");
    }

    var isPasswordCorrect = passwordHasher.Verify(request.Dto.Password, user.PasswordHash);

    if (user.Admin != null)
    {
      if (user.Admin.EmployeeId != request.Dto.EmployeeId ||
                !isPasswordCorrect)
      {
        return Result<AuthResponseDto>.Error("Invalid credentials");
      }

      var token = jwtToken.GenerateToken(user);

      return Result<AuthResponseDto>.Ok(new AuthResponseDto(
          user.Admin.Id,
          user.OrganizationId,
          user.Name,
          user.Email,
          user.Role.ToString(),
          token
          ));
    }
    else if (user.Faculty != null)
    {
      if (user.Faculty.EmployeeId != request.Dto.EmployeeId ||
               !isPasswordCorrect)
      {
        return Result<AuthResponseDto>.Error("Invalid credentials");
      }

      var token = jwtToken.GenerateToken(user);
      return Result<AuthResponseDto>.Ok(new AuthResponseDto(
          user.Faculty.Id,
          user.OrganizationId,
          user.Name,
          user.Email,
          user.Role.ToString(),
          token

      ));
    }
    return Result<AuthResponseDto>.Error("Invalid Credentials");
  }
}