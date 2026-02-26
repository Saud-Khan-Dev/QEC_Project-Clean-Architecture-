using MediatR;
using Qec.Application.Class.DTOs;
using Qec.Application.Common.Result;


namespace Qec.Application.Class.Query.GetClassById;

public record GetClassByIdQuery(int ClassId, int OrganizationId) : IRequest<Result<ClassResponseDto>>;