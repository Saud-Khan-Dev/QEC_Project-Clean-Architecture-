using MediatR;
using Qec.Application.Class.DTOs;
using Qec.Application.Common.Result;

namespace Qec.Application.Users.Student.Query.GetAllClasses;

public record GetAllClassesQuery(int OrganizationId) : IRequest<Result<List<ClassResponseDto>>>;