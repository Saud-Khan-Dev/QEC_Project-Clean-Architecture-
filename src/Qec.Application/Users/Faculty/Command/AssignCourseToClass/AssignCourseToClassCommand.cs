using MediatR;
using Qec.Application.Common.Result;
using Qec.Application.Users.Faculty.DTOs;

namespace Qec.Application.Users.Faculty.Command.AssignCourseToClass;

public record AssignCourseToClassCommand(AssignCourseToClassDto Dto) : IRequest<Result<bool>>;