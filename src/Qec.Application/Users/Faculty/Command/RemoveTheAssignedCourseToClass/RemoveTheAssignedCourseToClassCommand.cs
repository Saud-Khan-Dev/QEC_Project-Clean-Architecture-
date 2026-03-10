using MediatR;
using Qec.Application.Common.Result;

namespace Qec.Application.Users.Faculty.Command.RemoveTheAssignedCourseToClass;

public record RemoveTheAssignedCourseToClassCommand(int OrganizationId, int AssignmentId) : IRequest<Result<bool>>;