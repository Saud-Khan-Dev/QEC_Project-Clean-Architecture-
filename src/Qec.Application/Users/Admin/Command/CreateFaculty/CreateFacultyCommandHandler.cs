using MediatR;
using Qec.Application.Common.Interface.Token;
using Qec.Application.Common.Result;
using Qec.Application.Users.Common.DTOs;
using Qec.Domain.Behaviors.User;
using Qec.Domain.Entities.cs;
using Qec.Domain.Enums.Roles;
using Qec.Domain.Repository.IOrganizationRepository;
using Qec.Domain.Repository.IUserRepository;

namespace Qec.Application.Users.Admin.Command.CreateFaculty;

public class CreateFacultyCommandHandler(IUserRepository repository, IJwtToken jwtToken, IOrganizationRepository organizationRepository) : IRequestHandler<CreateFacultyCommand, Result<UserResponseDto>>
{
  public async Task<Result<UserResponseDto>> Handle(CreateFacultyCommand request, CancellationToken cancellationToken)
  {
    var isExist = await repository.GetUserByEmpId(request.Dto.OrganizationId, request.Dto.EmployeeId);
    if (isExist != null)
    {
      return Result<UserResponseDto>.Error("Employee Already Exist");
    }
    var organization = await organizationRepository.GetOrganizationById(request.Dto.OrganizationId);

    if (organization == null)
    {
      return Result<UserResponseDto>.Error("No Organization exist with this Id");
    }
    // var hashedPassword = passwordHasher.HashPassword(request.Dto.Password);
    var user = new User(request.Dto.Name, request.Dto.Email, request.Dto.Password, Role.Faculty);
    var newUser = await repository.AddAsync(user);
    var faculty = new Domain.Entities.cs.Faculty(newUser.Id, request.Dto.EmployeeId, request.Dto.Qualification);
    UserBehaviors.AttachFaculty(newUser, faculty);
    UserBehaviors.AssignOrganizationId(newUser, organization.Id);
    await repository.SaveChangesInUserTable();
    var token = jwtToken.GenerateToken(
        new GenerateTokenParamter(
        user.Admin!.Id,
        organization.Id,
        user.Email,
        user.Role
));
    var response = new UserResponseDto(
      newUser.Faculty!.Id,
      newUser.OrganizationId,
      newUser.Name,
      newUser.Email,
      Role.Faculty.ToString(),
    token

    );
    return Result<UserResponseDto>.Ok(response);
  }
}