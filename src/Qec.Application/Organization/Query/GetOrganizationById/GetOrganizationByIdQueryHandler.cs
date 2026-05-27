using MapsterMapper;
using MediatR;
using Qec.Application.Common.Result;
using Qec.Application.Organization.DTOs;
using Qec.Domain.Repository.IOrganizationRepository;

namespace Qec.Application.Organization.Query.GetOrganizationById;

public class GetOrganizationByIdQueryHandler(IOrganizationRepository organizationRepository, ICacheService cacheService, IMapper mapper) : IRequestHandler<GetOrganizationByIdQuery, Result<OrganizationResponseDto>>
{
  public async Task<Result<OrganizationResponseDto>> Handle(GetOrganizationByIdQuery request, CancellationToken cancellationToken)
  {
    var cacheKey = $"organizaton:{request.OrganizationId}";

    var isExist = await cacheService.GetAsync(cacheKey, () => organizationRepository.GetOrganizationById(request.OrganizationId), cancellationToken);
    if (isExist == null)
    {
      return Result<OrganizationResponseDto>.Error("Organization Not Found");
    }
    var result = mapper.Map<OrganizationResponseDto>(isExist);
    return Result<OrganizationResponseDto>.Ok(result);
  }
}

