using MediatR;
using Qec.Application.Common.Result;
using Qec.Domain.Entities.cs;
using Qec.Domain.Repository.IClassRepository;
using Qec.Domain.Repository.ICourseRepository;
using Qec.Domain.Repository.IOrganizationRepository;
using Qec.Domain.Repository.ITeachingAssignmentsRepository;
using Qec.Domain.Repository.IUserRepository;

namespace Qec.Application.Users.Faculty.Command.AssignCourseToClass;

public class AssignCourseToClassCommandHandler(ICourseRepository courseRepository, IOrganizationRepository organizationRepository, IUserRepository userRepository, ITeachingAssignmentsRepository teachingAssignmentsRepository, IClassRepository classRepository) : IRequestHandler<AssignCourseToClassCommand, Result<bool>>
{
  public async Task<Result<bool>> Handle(AssignCourseToClassCommand request, CancellationToken cancellationToken)
  {
    if (request.Dto.OrganizationId <= 0 || request.Dto.ClassId <= 0 || request.Dto.FacultyId <= 0 || request.Dto.CourseId <= 0)
    {
      return Result<bool>.Error("Provide the valid parameters");
    }

    var organization = await organizationRepository.GetOrganizationById(request.Dto.OrganizationId);
    if (organization == null)
    {
      return Result<bool>.Error("No Organization found");
    }

    var course = await courseRepository.GetCourseById(organization.Id, request.Dto.CourseId);
    if (course == null)
    {
      return Result<bool>.Error("Course not found");
    }

    var classId = await classRepository.GetClassById(organization.Id, request.Dto.ClassId);
    if (classId == null)
    {
      return Result<bool>.Error("Class not found");
    }

    var user = await userRepository.GetFacultyByIdAsync(organization.Id, request.Dto.FacultyId);
    if (user == null || user.Faculty == null)
    {
      return Result<bool>.Error("User not found");
    }

    var ts = new TeachingAssignment(organization.Id, user.Faculty.Id, course.Id, classId.Id);

    var teachingAssignment = await teachingAssignmentsRepository.AddTheAssignment(ts);
    if (teachingAssignment == null)
    {
      return Result<bool>.Error("Unable to assign course to class");
    }

    await teachingAssignmentsRepository.SaveChangesInTeachingAssignmentTable();
    return Result<bool>.Ok(true);
  }
}