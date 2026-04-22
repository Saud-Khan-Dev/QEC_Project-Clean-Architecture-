using System.ComponentModel.DataAnnotations;
using MediatR;
using Qec.Application.Common.Result;
using Qec.Domain.Repository.IOrganizationRepository;
using Qec.Domain.Repository.IUserRepository;

public class RemoveUserCommandHandler(IOrganizationRepository organizationRepository, IUserRepository userRepository) : IRequestHandler<RemoveUserCommand, Result<bool>>
{
  public async Task<Result<bool>> Handle(RemoveUserCommand request, CancellationToken cancellationToken)
  {
    if (request.OrganizationId <= 0 || request.UserId <= 0)
    {
      return Result<bool>.Error("Invalid Parameters");
    }

    var organization = await organizationRepository.GetOrganizationById(request.OrganizationId);
    if (organization == null)
    {
      return Result<bool>.Error("Organization Not Found");
    }

    var user = await userRepository.RemoveUser(organization.Id, request.UserId);
    if (!user)
    {
      return Result<bool>.Error("No User Found");
    }

    await userRepository.SaveChangesInUserTable();
    return Result<bool>.Ok(true);

  }
}