using MediatR;
using Qec.Application.Common.Interface.Token;
using Qec.Application.Common.Result;
using Qec.Application.Users.Common.DTOs;
using Qec.Domain.Behaviors.User;
using Qec.Domain.Entities.cs;
using Qec.Domain.Enums.Roles;
using Qec.Domain.Repository.IOrganizationRepository;
using Qec.Domain.Repository.IUserRepository;

namespace Qec.Application.Users.Student.Command.CreateAccount;

public class CreateAccountCommandHandler(IOrganizationRepository organizationRepository, IJwtToken jwtToken, IUserRepository userRepository) : IRequestHandler<CreateAccountCommand, Result<UserResponseDto>>
{
    public async Task<Result<UserResponseDto>> Handle(CreateAccountCommand request, CancellationToken cancellationToken)
    {
        var organization = await organizationRepository.GetOrganizationById(request.Dto.OrganizationId);

        if (organization == null)
        {
            return Result<UserResponseDto>.Error("No organization found");
        }

        var isUserExist = await userRepository.GetStudentByEmail(request.Dto.OrganizationId, request.Dto.Email);
        if (isUserExist != null)
        {
            return Result<UserResponseDto>.Error("User already exist with this email");
        }

        var user = new User(request.Dto.Name, request.Dto.Email, request.Dto.Password, Role.Student);
        var newUser = await userRepository.AddAsync(user);
        var student = new Domain.Entities.cs.Student(user.Id, false, false);
        UserBehaviors.AttachStudent(newUser, student);
        UserBehaviors.AssignOrganizationId(newUser, request.Dto.OrganizationId);
        organization.AddUsersToOrganization(user);
        await userRepository.SaveChangesInUserTable();
        var token = jwtToken.GenerateToken(
        new GenerateTokenParamter(
            newUser.Student!.Id,
            organization.Id,
            user.Email,
            user.Role
    )
    );
        var result = new UserResponseDto(
            newUser.Student!.Id,
            newUser.OrganizationId,
            newUser.Name,
            newUser.Email,
            Role.Student.ToString(),
            token
            );

        return Result<UserResponseDto>.Ok(result);
    }
}