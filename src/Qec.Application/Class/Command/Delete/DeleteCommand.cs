using MediatR;
using Qec.Application.Common.Result;

namespace Qec.Application.Class.Command.Delete;

public record DeleteCommand(int OrganizationId, int ClassId) : IRequest<Result<bool>>;