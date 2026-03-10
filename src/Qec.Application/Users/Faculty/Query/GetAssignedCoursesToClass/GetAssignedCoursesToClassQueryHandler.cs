using MediatR;
using Qec.Application.Common.Result;
using Qec.Application.Users.Faculty.DTOs;
using Qec.Domain.Repository.IOrganizationRepository;
using Qec.Domain.Repository.ITeachingAssignmentsRepository;
using Qec.Domain.Repository.IUserRepository;

namespace Qec.Application.Users.Faculty.Query.GetAssignedCoursesToClass;

public class GetAssignedCoursesToClassQueryHandler(IOrganizationRepository organizationRepository, ITeachingAssignmentsRepository teachingAssignmentsRepository, IUserRepository userRepository) : IRequestHandler<GetAssignedCoursesToClassQuery, Result<List<AssignedCourseToClassDto>>>
{
  public async Task<Result<List<AssignedCourseToClassDto>>> Handle(GetAssignedCoursesToClassQuery request, CancellationToken cancellationToken)
  {
    if (request.OrganizationId <= 0 || request.FacultyId <= 0)
    {
      return Result<List<AssignedCourseToClassDto>>.Error("Invalid Parameters");
    }
    var organization = await organizationRepository.GetOrganizationById(request.OrganizationId);
    if (organization == null)
    {
      return Result<List<AssignedCourseToClassDto>>.Error("No Organization found");
    }

    var user = await userRepository.GetFacultyByIdAsync(organization.Id, request.FacultyId);
    if (user == null || user.Faculty == null)
    {
      return Result<List<AssignedCourseToClassDto>>.Error("No user found");
    }

    var ts = await teachingAssignmentsRepository.GetAllTeacherAssignments(organization.Id, user.Faculty.Id);
    if (!ts.Any())
    {
      return Result<List<AssignedCourseToClassDto>>.Error("No courses or classes assigned yet");
    }

    var result = ts.Select(t => new AssignedCourseToClassDto(
      t.Id,
      new CourseDto(
        t.Course.Id,
        t.Course.CourseTitle
        ),
      new ClassDto(
        t.Class.Id,
        t.Class.ClassName
        )

      )).ToList();

    return Result<List<AssignedCourseToClassDto>>.Ok(result);


  }
}