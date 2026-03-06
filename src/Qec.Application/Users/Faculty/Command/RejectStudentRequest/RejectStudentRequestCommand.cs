using MediatR;
using Qec.Application.Common.Result;

namespace Qec.Application.Users.Faculty.Command.RejectStudentRequest;

public record RejectStudentRequestCommand(int OrganizationId, int RequestId) : IRequest<Result<bool>>;