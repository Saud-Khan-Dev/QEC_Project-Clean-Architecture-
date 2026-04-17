using MediatR;
using Qec.Application.Common.Result;
using Qec.Application.Users.Common.DTOs;


namespace Qec.Application.Users.Admin.Command.CreateAdmin;

public record CreateCommand(CreateAcademicPersonRequest Dto) : IRequest<Result<AuthResponseDto>>;