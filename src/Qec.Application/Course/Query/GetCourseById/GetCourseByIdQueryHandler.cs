using MapsterMapper;
using MediatR;
using Qec.Application.Common.Result;
using Qec.Application.Course.DTOs;
using Qec.Domain.Repository.ICourseRepository;

namespace Qec.Application.Course.Query.GetCourseById;

public class GetCourseByIdQueryHandler(ICourseRepository courseRepository, ICacheService cacheService, IMapper mapper) : IRequestHandler<GetCourseByIdQuery, Result<CourseResponseDto>>
{
  public async Task<Result<CourseResponseDto>> Handle(GetCourseByIdQuery request, CancellationToken cancellationToken)
  {
    var cacheKey = $"course:{request.OrganizationId}:{request.CourseId}";
    var course = await cacheService.GetAsync<Domain.Entities.cs.Course>(cacheKey, () => courseRepository.GetCourseById(request.OrganizationId, request.CourseId));
    if (course == null)
    {
      return Result<CourseResponseDto>.Error("Course not Found");
    }

    if (course.OrganizationId != request.OrganizationId)
    {
      return Result<CourseResponseDto>.Error("No such course in this organization");
    }

    return Result<CourseResponseDto>.Ok(mapper.Map<CourseResponseDto>(course));

  }
}