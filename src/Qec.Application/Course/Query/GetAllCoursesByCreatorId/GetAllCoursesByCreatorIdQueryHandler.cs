using MapsterMapper;
using MediatR;
using Qec.Application.Common.Result;
using Qec.Application.Course.DTOs;
using Qec.Domain.Repository.ICourseRepository;
using Qec.Domain.Repository.IOrganizationRepository;

namespace Qec.Application.Course.Query.GetAllCoursesByCreatorId;

public class GetAllCoursesByCreatorIdQueryHandler(IOrganizationRepository organizationRepository, ICourseRepository courseRepository, IMapper mapper) : IRequestHandler<GetAllCoursesByCreatorIdQuery, Result<List<CourseResponseDto>>>
{
  public async Task<Result<List<CourseResponseDto>>> Handle(GetAllCoursesByCreatorIdQuery request, CancellationToken cancellationToken)
  {
    var organization = await organizationRepository.GetOrganizationById(request.OrganizationId);
    if (organization == null)
    {
      return Result<List<CourseResponseDto>>.Error("No organization found");
    }

    var courses = await courseRepository.GetAllCoursesByCreatorId(request.OrganizationId, request.CreatedById);
    if (!courses.Any())
    {
      return Result<List<CourseResponseDto>>.Error("No courses created yet");
    }
    return Result<List<CourseResponseDto>>.Ok(mapper.Map<List<CourseResponseDto>>(courses));
  }
}