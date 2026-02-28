using MediatR;
using Qec.Application.Class.DTOs;
using Qec.Application.Common.Result;

namespace Qec.Application.Class.Command.Update;

public record UpdateClassCommand(int OrganizationId, int ClassId, ClassDto Dto) : IRequest<Result<ClassResponseDto>>;