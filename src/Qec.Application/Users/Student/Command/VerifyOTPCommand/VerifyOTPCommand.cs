using MediatR;
using Qec.Application.Common.Result;

public record VerifyOTPCommand(VerifyOTPDto Dto) : IRequest<Result<bool>>;