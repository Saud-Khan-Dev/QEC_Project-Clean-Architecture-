using MediatR;
using Qec.Application.Common.Result;

public record VerifyOTPQuery(VerifyOTPDto Dto) : IRequest<Result<ForgetPasswordResponseDto>>;