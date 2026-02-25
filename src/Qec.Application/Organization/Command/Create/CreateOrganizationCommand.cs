using MediatR;
using Qec.Application.Common.Result;
using Qec.Application.Organization.DTOs;

namespace Qec.Application.Organization.Command.Create;

public record CreateOrganizationCommand(CreateOrganizationDto Dto) : IRequest<Result<OrganizationResponseDto>>;