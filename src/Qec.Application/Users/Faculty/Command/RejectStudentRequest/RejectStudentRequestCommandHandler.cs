using MediatR;
using Qec.Application.Common.Result;
using Qec.Domain.Repository.IOrganizationRepository;
using Qec.Domain.Repository.IStudentRequestRepository;

namespace Qec.Application.Users.Faculty.Command.RejectStudentRequest;

public class RejectStudentRequestCommandHandler(IStudentRequestRepository studentRequestRepository, IOrganizationRepository organizationRepository) : IRequestHandler<RejectStudentRequestCommand, Result<bool>>
{
  public async Task<Result<bool>> Handle(RejectStudentRequestCommand request, CancellationToken cancellationToken)
  {
    var organization = await organizationRepository.GetOrganizationById(request.OrganizationId);
    if (organization == null)
    {
      return Result<bool>.Error("No Organization found");
    }

    var isRequestDelete = await studentRequestRepository.DeleteRequestForEnrollment(organization.Id, request.RequestId);

    if (!isRequestDelete)
    {
      return Result<bool>.Error("Unable to reject");
    }

    await studentRequestRepository.SaveChangesInStudentRequestTable();
    return Result<bool>.Ok(true);
  }
}