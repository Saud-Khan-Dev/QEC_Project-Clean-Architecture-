using MapsterMapper;
using MediatR;
using Qec.Application.Common.Result;
using Qec.Application.Organization.DTOs;
using Qec.Domain.Repository.IOrganizationRepository;

namespace Qec.Application.Organization.Query.GetAllOrganizations;

public class GetAllOrganizationsQueryHandler(IOrganizationRepository organizationRepository, IMapper mapper) : IRequestHandler<GetAllOrganizationsQuery, Result<List<GetAllOrganizationsDto>>>
{
  public async Task<Result<List<GetAllOrganizationsDto>>> Handle(GetAllOrganizationsQuery request, CancellationToken cancellationToken)
  {
    var organizations = await organizationRepository.GetAllOrganizations();
    if (!organizations.Any())
    {
      return Result<List<GetAllOrganizationsDto>>.Error("No Organizations");
    }
    return Result<List<GetAllOrganizationsDto>>.Ok(mapper.Map<List<GetAllOrganizationsDto>>(organizations));
  }
}