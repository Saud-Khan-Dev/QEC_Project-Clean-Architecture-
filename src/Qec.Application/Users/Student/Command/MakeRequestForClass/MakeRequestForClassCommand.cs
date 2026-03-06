using MediatR;
using Qec.Application.Common.Result;
using Qec.Application.Users.Student.DTOs;

namespace Qec.Application.Users.Student.Command.MakeRequestForClass;

public record MakeRequestForClassCommand(RequestForClassDto Dto) : IRequest<Result<RequestForClassResponseDto>>;