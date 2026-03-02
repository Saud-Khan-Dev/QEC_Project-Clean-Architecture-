using MediatR;
using Qec.Application.Common.Result;
using Qec.Application.Course.DTOs;

namespace Qec.Application.Course.Query.GetAllCoursesByCreatorId;

public record GetAllCoursesByCreatorIdQuery(int OrganizationId, int CreatedById) : IRequest<Result<List<CourseResponseDto>>>;