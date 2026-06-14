using MediatR;
using Qec.Application.Common.Interface.ICurrentUser;
using Qec.Application.Common.Result;
using Qec.Domain.Enums.Roles;
using Qec.Domain.Repository.IOrganizationRepository;
using Qec.Domain.Repository.IUserRepository;

public class DeleteOrganizationCommandHandler(IOrganizationRepository organizationRepository, ICacheService cacheService, ICurrentUser currentUser, IUserRepository userRepository) : IRequestHandler<DeleteOrganizationCommand, Result<bool>>
{
  public async Task<Result<bool>> Handle(DeleteOrganizationCommand request, CancellationToken cancellationToken)
  {
    if (request.OrganizationId <= 0)
    {
      return Result<bool>.Error("Invliad Parameters");
    }
    var userId = currentUser.CurrentUserId;
    var user = await userRepository.GetSuperUserByIdAsync(userId);
    if (user == null)
    {
      return Result<bool>.Error("No User found");
    }
    var role = currentUser.CurrentUserRole;
    if (role != Role.SuperAdmin.ToString())
    {
      return Result<bool>.Error("You are not authorized");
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