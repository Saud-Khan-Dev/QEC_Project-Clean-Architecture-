using MapsterMapper;
using MediatR;
using Qec.Application.Class.DTOs;
using Qec.Application.Common.Result;
using Qec.Domain.Repository.ICourseRepository;

namespace Qec.Application.Course.Query.GetCourseById;

public class GetCourseByIdQueryHandler(ICourseRepository courseRepository, IMapper mapper) : IRequestHandler<GetCourseByIdQuery, Result<ClassResponseDto>>
{
  public async Task<Result<ClassResponseDto>> Handle(GetCourseByIdQuery request, CancellationToken cancellationToken)
  {

    var course = await courseRepository.GetCourseById(request.CourseId);
    if (course == null)
    {
      return Result<ClassResponseDto>.Error("Course not Found");
    }

    if (course.OrganizationId != request.OrganizationId)
    {
      return Result<ClassResponseDto>.Error("No such course in this organization");
    }

    return Result<ClassResponseDto>.Ok(mapper.Map<ClassResponseDto>(course));

  }
}