using MapsterMapper;
using MediatR;
using Qec.Application.Class.DTOs;
using Qec.Application.Common.Result;
using Qec.Domain.Repository.IClassRepository;
using Qec.Domain.Repository.IOrganizationRepository;

namespace Qec.Application.Class.Query.GetAllClassesByOrgId;

public class GetAllClassesByOrgIdQueryHandler(IOrganizationRepository organizationRepository, IMapper mapper, IClassRepository classRepository, ICacheService cacheService) : IRequestHandler<GetAllClassesByOrgIdQuery, Result<List<ClassResponseDto>>>
{
    public async Task<Result<List<ClassResponseDto>>> Handle(GetAllClassesByOrgIdQuery request, CancellationToken cancellationToken)
    {
        if (request.OrganizationId <= 0)
        {
            return Result<List<ClassResponseDto>>.Error("Provide the valid parameters");
        }

        var organization = await organizationRepository.GetOrganizationById(request.OrganizationId);
        if (organization == null)
        {
            return Result<List<ClassResponseDto>>.Error("No Organization Found");
        }
        var cacheKey = $"organizaton:{request.OrganizationId}:classes";

        var classes = await cacheService.GetAsync(cacheKey, () => classRepository.GetAllClassesByOrgId(organization.Id), cancellationToken);
        if (classes is null || !classes.Any())
        {
            return Result<List<ClassResponseDto>>.Error("No Classes Created Yet");
        }

        return Result<List<ClassResponseDto>>.Ok(mapper.Map<List<ClassResponseDto>>(classes));
    }
}