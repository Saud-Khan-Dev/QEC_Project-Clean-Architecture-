using MediatR;
using Qec.Application.Common.Result;
using Qec.Application.Course.DTOs;

namespace Qec.Application.Course.Command.UpdateCourse;

public record UpdateCourseCommand(int OrganizationId, int CourseId, UpdateCourseDto Dto):IRequest<Result<CourseResponseDto>>;