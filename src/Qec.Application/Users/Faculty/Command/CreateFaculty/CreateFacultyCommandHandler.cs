using MapsterMapper;
using MediatR;
using Qec.Application.Common.Result;
using Qec.Application.Users.Common.DTOs;
using Qec.Domain.Behaviors.User;
using Qec.Domain.Entities.cs;
using Qec.Domain.Enums.Roles;
using Qec.Domain.Repository.IUserRepository;

namespace Qec.Application.Users.Faculty.Command.CreateFaculty;

public class CreateFacultyCommandHandler(IUserRepository repository, IMapper mapper) : IRequestHandler<CreateFacultyCommand, Result<UserResponse>>
{
  public async Task<Result<UserResponse>> Handle(CreateFacultyCommand request, CancellationToken cancellationToken)
  {
    var isExist = await repository.GetUserByEmpId(request.Dto.EmployeeId);
    if (isExist != null)
    {
      return Result<UserResponse>.Error("Employee Already Exist");
    }
    var user = new User(request.Dto.Name, request.Dto.Email, request.Dto.Password, Role.Faculty);
    var newUser = await repository.AddAsync(user);
    var faculty = new Domain.Entities.cs.Faculty(newUser.Id, request.Dto.EmployeeId, request.Dto.Qualification);
    UserBehaviors.AttachFaculty(newUser, faculty);
    // var repoonse = await repository.UpdateUser(user);
    await repository.SaveChangesInDb();
    return Result<UserResponse>.Ok(mapper.Map<UserResponse>(newUser) with { Token = "this-is-token" });
  }
}