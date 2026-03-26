using MapsterMapper;
using MediatR;
using Qec.Application.Common.Result;
using Qec.Application.Organization.DTOs;
using Qec.Domain.Repository.IOrganizationRepository;

namespace Qec.Application.Organization.Command.Create;

public class CreateOrganizationCommandHandler(IOrganizationRepository organizationRepository, IMapper mapper) : IRequestHandler<CreateOrganizationCommand, Result<OrganizationResponseDto>>
{
  public async Task<Result<OrganizationResponseDto>> Handle(CreateOrganizationCommand request, CancellationToken cancellationToken)
  {
    var isOrganizationExist = await organizationRepository.GetOrganizationByCode(request.Dto.Code);
    if (isOrganizationExist != null)
    {
      return Result<OrganizationResponseDto>.Error("Please Select Unique Code For Your Organization");
    }

    var organization = new Domain.Entities.cs.Organization(request.Dto.Name,
    request.Dto.Code,
    request.Dto.Description,
    request.Dto.OrganizationType
    );

    var result = await organizationRepository.AddOrganization(organization);
    await organizationRepository.SaveChangesInOrganizationTable();
    return Result<OrganizationResponseDto>.Ok(mapper.Map<OrganizationResponseDto>(result));

  }
}