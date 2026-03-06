using MediatR;
using Qec.Application.Common.Result;
using Qec.Application.Organization.DTOs;

namespace Qec.Application.Organization.Query.GetAllOrganizations;

public record GetAllOrganizationsQuery : IRequest<Result<List<GetAllOrganizationsDto>>>;