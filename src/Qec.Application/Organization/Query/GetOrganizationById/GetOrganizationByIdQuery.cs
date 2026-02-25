using MediatR;
using Qec.Application.Common.Result;
using Qec.Application.Organization.DTOs;

namespace Qec.Application.Organization.Query.GetOrganizationById;

public record GetOrganizationByIdQuery(int OrganizationId):IRequest<Result<OrganizationResponseDto>>;