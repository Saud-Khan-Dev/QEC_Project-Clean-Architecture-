using MediatR;
using Qec.Application.Common.Result;
using Qec.Application.Course.DTOs;

namespace Qec.Application.Course.Query.GetCourseByClassId;

public record GetCourseByClassIdQuery(int OrganizationId, int ClassId) : IRequest<Result<CourseResponseDto>>;