using MediatR;
using Qec.Application.Common.Result;
using Qec.Application.Users.Common.DTOs;
using Qec.Domain.Enums.Roles;
using Qec.Domain.Repository.IOrganizationRepository;
using Qec.Domain.Repository.IUserRepository;

namespace Qec.Application.Users.Common.StaffLoginQuery;

public class StaffLoginQueryHandler(IOrganizationRepository organizationRepository, IUserRepository userRepository) : IRequestHandler<StaffLoginQuery, Result<UserResponse>>
{
  public async Task<Result<UserResponse>> Handle(StaffLoginQuery request, CancellationToken cancellationToken)
  {
    var organization = await organizationRepository.GetOrganizationById(request.Dto.OrganizationId);
    if (organization == null)
    {
      return Result<UserResponse>.Error("No organization found");
    }

    var userEmp = await userRepository.GetUserByEmpId(request.Dto.OrganizationId, request.Dto.EmployeeId);
    if (userEmp == null)
    {
      return Result<UserResponse>.Error("User not found");
    }
    var user = await userRepository.GetStaffByEmail(request.Dto.OrganizationId, request.Dto.Email);
    if (user == null)
    {
      return Result<UserResponse>.Error("User not found");
    }

    if (user.Admin != null)
    {
      if (user.Admin.EmployeeId != request.Dto.EmployeeId ||
                user.PasswordHash != request.Dto.Password)
      {
        return Result<UserResponse>.Error("Invalid credentials");
      }

      return Result<UserResponse>.Ok(new UserResponse(
          user.Admin.Id,
          user.OrganizationId,
          user.Name,
          user.Email,
          Role.Admin.ToString()
          // jwtToken.GenerateToken(user)
          ));
    }
    else if (user.Faculty != null)
    {
      if (user.Faculty.EmployeeId != request.Dto.EmployeeId ||
                user.PasswordHash != request.Dto.Password)
      {
        return Result<UserResponse>.Error("Invalid credentials");
      }

      return Result<UserResponse>.Ok(new UserResponse(
          user.Faculty.Id,
          user.OrganizationId,
          user.Name,
          user.Email,
          Role.Faculty.ToString()
          // jwtToken.GenerateToken(user)

      ));
    }
    return Result<UserResponse>.Error("Invalid Credentials");
  }
}