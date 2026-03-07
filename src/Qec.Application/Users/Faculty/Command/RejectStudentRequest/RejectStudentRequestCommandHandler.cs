using MediatR;
using Qec.Application.Common.Result;
using Qec.Domain.Repository.IOrganizationRepository;
using Qec.Domain.Repository.IStudentRequestRepository;
using Qec.Domain.Repository.IUserRepository;

namespace Qec.Application.Users.Faculty.Command.RejectStudentRequest;

public class RejectStudentRequestCommandHandler(IStudentRequestRepository studentRequestRepository, IUserRepository userRepository, IOrganizationRepository organizationRepository) : IRequestHandler<RejectStudentRequestCommand, Result<bool>>
{
  public async Task<Result<bool>> Handle(RejectStudentRequestCommand request, CancellationToken cancellationToken)
  {
    var organization = await organizationRepository.GetOrganizationById(request.OrganizationId);
    if (organization == null)
    {
      return Result<bool>.Error("No Organization found");
    }

    var isRequestDelete = await studentRequestRepository.DeleteRequestForEnrollment(organization.Id, request.RequestId);

    if (isRequestDelete == null)
    {
      return Result<bool>.Error("Unable to reject");
    }
    var user = await userRepository.GetStudentByIdAsync(organization.Id, isRequestDelete.StudentId);
    if (user == null || user.Student == null)
    {
      return Result<bool>.Error("User Not Found");
    }
    user.Student.IsEnrollmentRequestAccepted = false;
    user.Student.IsEnrollmentInPending = false;

    await userRepository.UpdateUser(user);

    await studentRequestRepository.SaveChangesInStudentRequestTable();
    return Result<bool>.Ok(true);
  }
}