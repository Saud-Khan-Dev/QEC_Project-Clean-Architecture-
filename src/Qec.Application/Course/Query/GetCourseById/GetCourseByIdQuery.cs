using MediatR;
using Qec.Application.Common.Result;
using Qec.Application.Course.DTOs;

namespace Qec.Application.Course.Query.GetCourseById;

public record GetCourseByIdQuery(int OrganizationId, int CourseId):IRequest<Result<CourseResponseDto>>;