using MapsterMapper;
using MediatR;
using Qec.Application.Common.Result;
using Qec.Application.Organization.DTOs;
using Qec.Domain.Repository.IOrganizationRepository;

namespace Qec.Application.Organization.Query.GetAllOrganizations;

public class GetAllOrganizationsQueryHandler(IOrganizationRepository organizationRepository, IMapper mapper, ICacheService cacheService) : IRequestHandler<GetAllOrganizationsQuery, Result<List<GetAllOrganizationsDto>>>
{
  public async Task<Result<List<GetAllOrganizationsDto>>> Handle(GetAllOrganizationsQuery request, CancellationToken cancellationToken)
  {
    var cacheKey = $"organizaton:all";
    var organizations = await cacheService.GetAsync(cacheKey, () => organizationRepository.GetAllOrganizations()!, cancellationToken);
    if (organizations == null || !organizations.Any())
    {
      return Result<List<GetAllOrganizationsDto>>.Error("No Organizations");
    }
    return Result<List<GetAllOrganizationsDto>>.Ok(mapper.Map<List<GetAllOrganizationsDto>>(organizations));
  }
}