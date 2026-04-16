using MediatR;
using Qec.Application.Common.Interface.Token;
using Qec.Application.Common.Result;
using Qec.Application.Users.Common.DTOs;
using Qec.Domain.Behaviors.User;
using Qec.Domain.Entities.cs;
using Qec.Domain.Enums.Roles;
using Qec.Domain.Repository.IOrganizationRepository;
using Qec.Domain.Repository.IUserRepository;

namespace Qec.Application.Users.Admin.Command.CreateAdmin;

public class CreateCommandHandler(IUserRepository repository, IJwtToken jwtToken, IOrganizationRepository organizationRepository) : IRequestHandler<CreateCommand, Result<UserResponseDto>>
{
  public async Task<Result<UserResponseDto>> Handle(CreateCommand request, CancellationToken cancellationToken)
  {
    var isUserExist = await repository.GetUserByEmpId(request.Dto.OrganizationId, request.Dto.EmployeeId);
    if (isUserExist != null)
    {
      return Result<UserResponseDto>.Error("Already User exist with this Id");
    }

    var organization = await organizationRepository.GetOrganizationById(request.Dto.OrganizationId);

    if (organization == null)
    {
      return Result<UserResponseDto>.Error("No Organization exist with this Id");
    }
    // var hashedPassword = passwordHasher.HashPassword(request.Dto.Password);
    var user = new User(request.Dto.Name, request.Dto.Email, request.Dto.Password, Role.Admin, request.Dto.Gender, request.Dto.PhoneNumber);
    var newUser = await repository.AddAsync(user);
    var admin = new Domain.Entities.cs.Admin(newUser.Id, request.Dto.EmployeeId, request.Dto.Qualification);
    UserBehaviors.AttachAdmin(newUser, admin);
    UserBehaviors.AssignOrganizationId(newUser, request.Dto.OrganizationId);
    organization.AddUsersToOrganization(user);
    await repository.SaveChangesInUserTable();
    var token = jwtToken.GenerateToken(user);

    var response = new UserResponseDto(
       newUser.Admin!.Id,
       newUser.OrganizationId,
       newUser.Name,
       newUser.Email,
       Role.Admin.ToString(),
       newUser.PhoneNumber!,
       newUser.Gender.ToString()!,
      token
      );
    return Result<UserResponseDto>.Ok(response);
  }
}