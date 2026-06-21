using MediatR;
using Qec.Application.Common.Result;

public record ForgetPasswordCommand(int OrganizationId,string Email) : IRequest<Result<bool>>;