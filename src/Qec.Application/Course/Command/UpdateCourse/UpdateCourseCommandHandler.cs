using MapsterMapper;
using MediatR;
using Qec.Application.Common.Result;
using Qec.Application.Course.DTOs;
using Qec.Domain.Repository.ICourseRepository;

namespace Qec.Application.Course.Command.UpdateCourse;

public class UpdateCourseCommandHandler(ICourseRepository courseRepository, IMapper mapper, ICacheService cacheService) : IRequestHandler<UpdateCourseCommand, Result<CourseResponseDto>>
{
    public async Task<Result<CourseResponseDto>> Handle(UpdateCourseCommand request, CancellationToken cancellationToken)
    {
        if (request.CourseId <= 0 || request.OrganizationId <= 0)
        {
            return Result<CourseResponseDto>.Error("Invalid parameters");
        }

        var course = await courseRepository.GetCourseById(request.OrganizationId,request.CourseId);
        if (course == null)
        {
            return Result<CourseResponseDto>.Error("No course found");
        }

        if (course.OrganizationId != request.OrganizationId)
        {
            return Result<CourseResponseDto>.Error("No such course in this organization");
        }

        course.UpdateDetails(
           request.Dto.CourseTitle,
           request.Dto.Description,
           request.Dto.LectureHours,
           request.Dto.LabHours,
           request.Dto.IsElective,
           request.Dto.IsActive
       );

        var cacheKey = $"organizaton:{request.OrganizationId}:course{request.CourseId}";
        await cacheService.RemoveAsync(cacheKey,cancellationToken);
        await courseRepository.SaveCourseInTable();
        return Result<CourseResponseDto>.Ok(mapper.Map<CourseResponseDto>(course));
    }
}