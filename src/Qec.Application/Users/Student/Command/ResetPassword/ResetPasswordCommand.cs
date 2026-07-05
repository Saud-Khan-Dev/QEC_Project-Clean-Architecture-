using MediatR;
using Qec.Application.Common.Result;

public record ResetPasswordCommand(
 ResetPasswordDto Dto
) : IRequest<Result<bool>>;