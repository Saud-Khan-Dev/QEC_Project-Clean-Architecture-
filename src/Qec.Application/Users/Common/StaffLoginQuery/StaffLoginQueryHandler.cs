using MediatR;
using Qec.Application.Common.Interface.Token;
using Qec.Application.Common.Result;
using Qec.Application.Users.Common.DTOs;
using Qec.Domain.Enums.Roles;
using Qec.Domain.Repository.IOrganizationRepository;
using Qec.Domain.Repository.IUserRepository;

namespace Qec.Application.Users.Common.StaffLoginQuery;

public class StaffLoginQueryHandler(IOrganizationRepository organizationRepository, IJwtToken jwtToken, IUserRepository userRepository) : IRequestHandler<StaffLoginQuery, Result<UserResponseDto>>
{
  public async Task<Result<UserResponseDto>> Handle(StaffLoginQuery request, CancellationToken cancellationToken)
  {
    var organization = await organizationRepository.GetOrganizationById(request.Dto.OrganizationId);
    if (organization == null)
    {
      return Result<UserResponseDto>.Error("No organization found");
    }

    var userEmp = await userRepository.GetUserByEmpId(request.Dto.OrganizationId, request.Dto.EmployeeId);
    if (userEmp == null)
    {
      return Result<UserResponseDto>.Error("User not found");
    }
    var user = await userRepository.GetStaffByEmail(request.Dto.OrganizationId, request.Dto.Email);
    if (user == null)
    {
      return Result<UserResponseDto>.Error("User not found");
    }

    if (user.Admin != null)
    {
      if (user.Admin.EmployeeId != request.Dto.EmployeeId ||
                user.PasswordHash != request.Dto.Password)
      {
        return Result<UserResponseDto>.Error("Invalid credentials");
      }
      var token = jwtToken.GenerateToken(
      new GenerateTokenParamter(
        user.Admin.Id,
        organization.Id,
        user.Email,
        user.Role
    )
    );

      return Result<UserResponseDto>.Ok(new UserResponseDto(
          user.Admin.Id,
          user.OrganizationId,
          user.Name,
          user.Email,
          Role.Admin.ToString(),
          token
          ));
    }
    else if (user.Faculty != null)
    {
      if (user.Faculty.EmployeeId != request.Dto.EmployeeId ||
                user.PasswordHash != request.Dto.Password)
      {
        return Result<UserResponseDto>.Error("Invalid credentials");
      }

      var token = jwtToken.GenerateToken(
        new GenerateTokenParamter(
          user.Faculty.Id,
          organization.Id,
          user.Email,
          user.Role
        ));

      return Result<UserResponseDto>.Ok(new UserResponseDto(
          user.Faculty.Id,
          user.OrganizationId,
          user.Name,
          user.Email,
          Role.Faculty.ToString(),
      token

      ));
    }
    return Result<UserResponseDto>.Error("Invalid Credentials");
  }
}