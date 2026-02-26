using MediatR;
using Qec.Application.Class.DTOs;
using Qec.Application.Common.Result;
namespace Qec.Application.Class.Command.Create;

public record CreateClassCommand(ClassDto Dto) : IRequest<Result<ClassResponseDto>>;