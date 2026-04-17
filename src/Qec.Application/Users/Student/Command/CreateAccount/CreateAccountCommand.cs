using MediatR;
using Qec.Application.Common.Result;
using Qec.Application.Users.Common.DTOs;
using Qec.Application.Users.Student.DTOs;

namespace Qec.Application.Users.Student.Command.CreateAccount;

public record CreateAccountCommand(CreateAccountDto Dto) : IRequest<Result<AuthResponseDto>>;