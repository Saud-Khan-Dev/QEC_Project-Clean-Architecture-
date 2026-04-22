using System.Runtime.CompilerServices;
using MediatR;
using Qec.Application.Common.Result;

public record RemoveUserCommand(int OrganizationId, int UserId) : IRequest<Result<bool>>;