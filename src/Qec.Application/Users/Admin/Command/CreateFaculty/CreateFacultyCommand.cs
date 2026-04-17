using MediatR;
using Qec.Application.Common.Result;
using Qec.Application.Users.Common.DTOs;

namespace Qec.Application.Users.Admin.Command.CreateFaculty;

public record CreateFacultyCommand(CreateAcademicPersonRequest Dto) : IRequest<Result<AuthResponseDto>>;