using MediatR;
using Qec.Application.Common.Result;
using Qec.Application.Users.Faculty.DTOs;

namespace Qec.Application.Users.Faculty.Command.AcceptStudentRequest;

public record AcceptStudentRequestCommand(RequestDto Dto) : IRequest<Result<bool>>;