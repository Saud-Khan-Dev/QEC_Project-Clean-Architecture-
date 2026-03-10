using MediatR;
using Qec.Application.Class.DTOs;
using Qec.Application.Common.Result;

namespace Qec.Application.Class.Query.GetAllClassesByOrgId;

public record GetAllClassesByOrgIdQuery(int OrganizationId):IRequest<Result<List<ClassResponseDto>>>;