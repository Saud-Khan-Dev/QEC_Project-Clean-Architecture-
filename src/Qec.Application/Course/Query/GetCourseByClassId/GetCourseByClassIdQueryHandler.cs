using MapsterMapper;
using MediatR;
using Qec.Application.Common.Result;
using Qec.Application.Course.DTOs;
using Qec.Domain.Repository.IClassRepository;
using Qec.Domain.Repository.IOrganizationRepository;
using Qec.Domain.Repository.ITeachingAssignmentsRepository;

namespace Qec.Application.Course.Query.GetCourseByClassId;

public class GetCourseByClassIdQueryHandler(IOrganizationRepository organizationRepository, IClassRepository classRepository, IMapper mapper, ITeachingAssignmentsRepository teachingAssignmentsRepository) : IRequestHandler<GetCourseByClassIdQuery, Result<CourseResponseDto>>
{
  public async Task<Result<CourseResponseDto>> Handle(GetCourseByClassIdQuery request, CancellationToken cancellationToken)
  {
    if (request.OrganizationId <= 0 || request.ClassId <= 0)
    {
      return Result<CourseResponseDto>.Error("Invalid Parameters");
    }

    var organization = await organizationRepository.GetOrganizationById(request.OrganizationId);
    if (organization == null)
    {
      return Result<CourseResponseDto>.Error("No organization Found");
    }

    var classid = await classRepository.GetClassById(organization.Id, request.ClassId);
    if (classid == null)
    {
      return Result<CourseResponseDto>.Error("No class Found");
    }

    var course = await teachingAssignmentsRepository.GetCourseByClassId(organization.Id, classid.Id);
    if (course == null)
    {
      return Result<CourseResponseDto>.Error("No course is assigned yet to this class");
    }
    return Result<CourseResponseDto>.Ok(mapper.Map<CourseResponseDto>(course.Course));
  }
}