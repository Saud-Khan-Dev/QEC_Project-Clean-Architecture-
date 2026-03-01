using MediatR;
using Qec.Application.Common.Result;

namespace Qec.Application.Course.Command.DeleteCourse;

public record DeleteCourseCommand(int OrganizationId, int CourseId) : IRequest<Result<bool>>;