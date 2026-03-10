using MediatR;
using Qec.Application.Common.Result;
using Qec.Application.Users.Student.DTOs;
using Qec.Domain.Repository.IOrganizationRepository;
using Qec.Domain.Repository.IStudentEnrollmentInClass;
using Qec.Domain.Repository.IUserRepository;

namespace Qec.Application.Users.Student.Query.GetEnrolledInClass;

public class GetEnrolledInClassQueryHandler(IUserRepository userRepository, IOrganizationRepository organizationRepository, IStudentEnrollmentInClass studentEnrollmentInClass) : IRequestHandler<GetEnrolledInClassQuery, Result<List<EnrollmentDto>>>
{
  public async Task<Result<List<EnrollmentDto>>> Handle(GetEnrolledInClassQuery request, CancellationToken cancellationToken)
  {
    if (request.OrganizationId <= 0 || request.StudentId <= 0)
    {
      return Result<List<EnrollmentDto>>.Error("Provide the valid parameters");
    }
    var organization = await organizationRepository.GetOrganizationById(request.OrganizationId);
    if (organization == null)
    {
      return Result<List<EnrollmentDto>>.Error("No organization found");
    }

    var user = await userRepository.GetStudentByIdAsync(organization.Id, request.StudentId);
    if (user == null || user.Student == null)
    {
      return Result<List<EnrollmentDto>>.Error("No user found");
    }

    var enrollments = await studentEnrollmentInClass.GetEnrollment(organization.Id, user.Student.Id);

    if (!enrollments.Any())
    {
      return Result<List<EnrollmentDto>>.Error("Not Enrolled in classes yet");
    }

    var result = enrollments.Select(
      e => new EnrollmentDto(
        e.Id,
        e.OrganizationId,
        e.ClassId,
        e.Class.ClassName,
        e.EnrolledAt,
        e.IsActive
        )
      ).ToList();
    return Result<List<EnrollmentDto>>.Ok(result);
  }
}