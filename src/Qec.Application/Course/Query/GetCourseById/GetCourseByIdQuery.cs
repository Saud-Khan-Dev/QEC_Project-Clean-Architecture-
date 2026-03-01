using MediatR;
using Qec.Application.Class.DTOs;
using Qec.Application.Common.Result;

namespace Qec.Application.Course.Query.GetCourseById;

public record GetCourseByIdQuery(int OrganizationId, int CourseId):IRequest<Result<ClassResponseDto>>;