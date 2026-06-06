using MediatR;
using Qec.Application.Common.Interface.Security;
using Qec.Application.Common.Interface.Token;
using Qec.Application.Common.Result;
using Qec.Application.Users.Common.DTOs;
using Qec.Domain.Behaviors.User;
using Qec.Domain.Entities.cs;
using Qec.Domain.Enums.Roles;
using Qec.Domain.Repository.IOrganizationRepository;
using Qec.Domain.Repository.IUserRepository;

namespace Qec.Application.Users.Student.Command.CreateAccount;

public class CreateAccountCommandHandler(IOrganizationRepository organizationRepository, IJwtToken jwtToken, IUserRepository userRepository, IPasswordHasher passwordHasher) : IRequestHandler<CreateAccountCommand, Result<AuthResponseDto>>
{
    public async Task<Result<AuthResponseDto>> Handle(CreateAccountCommand request, CancellationToken cancellationToken)
    {
        var organization = await organizationRepository.GetOrganizationById(request.Dto.OrganizationId);

        if (organization == null)
        {
            return Result<AuthResponseDto>.Error("No organization found");
        }

        var isUserExist = await userRepository.GetStudentByEmail(request.Dto.OrganizationId, request.Dto.Email);
        if (isUserExist != null)
        {
            return Result<AuthResponseDto>.Error("User already exist with this email");
        }
        var hashedPassword = passwordHasher.HashPassword(request.Dto.Password);
        var user = new User(request.Dto.Name, request.Dto.Email, hashedPassword, Role.Student, request.Dto.Gender, request.Dto.PhoneNumber);
        var newUser = await userRepository.AddAsync(user);
        var student = new Domain.Entities.cs.Student(user.Id, false, false);
        UserBehaviors.AttachStudent(newUser, student);
        UserBehaviors.AssignOrganizationId(newUser, request.Dto.OrganizationId);
        organization.AddUsersToOrganization(user);
        await userRepository.SaveChangesInUserTable();
        var token = jwtToken.GenerateToken(user);
        var result = new AuthResponseDto(
            newUser.Student!.Id,
            newUser.OrganizationId,
            newUser.Name,
            newUser.Email,
            user.Role.ToString(),
            token
            );

        return Result<AuthResponseDto>.Ok(result);
    }
}