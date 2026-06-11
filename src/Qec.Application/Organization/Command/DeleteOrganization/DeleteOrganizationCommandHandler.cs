using MediatR;
using Qec.Application.Common.Result;
using Qec.Domain.Repository.IOrganizationRepository;

public class DeleteOrganizationCommandHandler(IOrganizationRepository organizationRepository, ICacheService cacheService) : IRequestHandler<DeleteOrganizationCommand, Result<bool>>
{
  public async Task<Result<bool>> Handle(DeleteOrganizationCommand request, CancellationToken cancellationToken)
  {
    if (request.OrganizationId <= 0)
    {
      return Result<bool>.Error("Invliad Parameters");
    }
    var organization = await organizationRepository.GetOrganizationById(request.OrganizationId);
    if (organization == null)
    {
      return Result<bool>.Error("No Organization Found");
    }
    var cacheKeySpecificOrg = $"organizaton:{request.OrganizationId}";
    var cacheKeyAllOrgs = $"organizaton:all";

    await cacheService.RemoveAsync(cacheKeySpecificOrg, cancellationToken);
    await cacheService.RemoveAsync(cacheKeyAllOrgs, cancellationToken);
    await organizationRepository.RemoveOrganization(organization.Id);
    await organizationRepository.SaveChangesInOrganizationTable();
    return Result<bool>.Ok(true);
  }
}