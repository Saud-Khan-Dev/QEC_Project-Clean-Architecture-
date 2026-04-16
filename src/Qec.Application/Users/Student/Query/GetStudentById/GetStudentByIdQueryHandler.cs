using MediatR;
using Qec.Application.Common.Result;
using Qec.Application.Users.Student.DTOs;
using Qec.Domain.Enums.Roles;
using Qec.Domain.Repository.IOrganizationRepository;
using Qec.Domain.Repository.IUserRepository;

namespace Qec.Application.Users.Student.Query.GetStudentById;

public class GetStudentByIdQueryHandler(
    IOrganizationRepository organizationRepository,
    IUserRepository userRepository
) : IRequestHandler<GetStudentByIdQuery, Result<StudentInformantionDto>>
{
    public async Task<Result<StudentInformantionDto>> Handle(
        GetStudentByIdQuery request,
        CancellationToken cancellationToken
    )
    {
        if (request.OrganizationId <= 0 || request.StudentId <= 0)
        {
            return Result<StudentInformantionDto>.Error("Provide the valid parameters");
        }
        var organization = await organizationRepository.GetOrganizationById(request.OrganizationId);
        if (organization == null)
        {
            return Result<StudentInformantionDto>.Error("No organization found");
        }

        var user = await userRepository.GetUserByIdAsync(organization.Id, request.StudentId);
        if (user == null || user.Student == null)
        {
            return Result<StudentInformantionDto>.Error("No user found");
        }
        var result = new StudentInformantionDto(
            user.Student.Id,
            user.OrganizationId,
            user.Name,
            user.Email,
            Role.Student.ToString(),
            user.IsActive,
            user.PhoneNumber,
            user.Gender.ToString(),
            user.DateOfJoining
        );
        return Result<StudentInformantionDto>.Ok(result);
    }
}

