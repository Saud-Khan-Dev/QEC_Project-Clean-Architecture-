using MapsterMapper;
using MediatR;
using Qec.Application.Common.Result;
using Qec.Application.Users.Faculty.DTOs;
using Qec.Domain.Repository.IClassRepository;
using Qec.Domain.Repository.IOrganizationRepository;
using Qec.Domain.Repository.IStudentEnrollmentInClass;

namespace Qec.Application.Users.Faculty.Query.GetEnrolledStudentInClass;

public class GetEnrolledStudentInClassQueryHandler(IOrganizationRepository organizationRepository, IClassRepository classRepository, IStudentEnrollmentInClass studentEnrollmentInClass, IMapper mapper) : IRequestHandler<GetEnrolledStudentInClassQuery, Result<List<EnrolledStudentDto>>>
{
  public async Task<Result<List<EnrolledStudentDto>>> Handle(GetEnrolledStudentInClassQuery request, CancellationToken cancellationToken)
  {
    if (request.OrganizationId <= 0 || request.ClassId <= 0)
    {
      return Result<List<EnrolledStudentDto>>.Error("Provide Valid parameters");
    }

    var organization = await organizationRepository.GetOrganizationById(request.OrganizationId);
    if (organization == null)
    {
      return Result<List<EnrolledStudentDto>>.Error("No organization");
    }

    var classId = await classRepository.GetClassById(organization.Id, request.ClassId);
    if (classId == null)
    {
      return Result<List<EnrolledStudentDto>>.Error("No Class");
    }

    var enrolledStduents = await studentEnrollmentInClass.GetEnrolledStudentsInClass(organization.Id, classId.Id);

    if (!enrolledStduents.Any())
    {
      return Result<List<EnrolledStudentDto>>.Error("No students enrolled yet");
    }

    var result = mapper.Map<List<EnrolledStudentDto>>(enrolledStduents);
    return Result<List<EnrolledStudentDto>>.Ok(result);
  }
}