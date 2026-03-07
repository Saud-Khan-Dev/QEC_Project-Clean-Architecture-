using MediatR;
using Qec.Application.Common.Result;
using Qec.Domain.Entities.cs;
using Qec.Domain.Repository.IOrganizationRepository;
using Qec.Domain.Repository.IStudentEnrollmentInClass;
using Qec.Domain.Repository.IStudentRequestRepository;
using Qec.Domain.Repository.IUserRepository;

namespace Qec.Application.Users.Faculty.Command.AcceptStudentRequest;

public class AcceptStudentRequestCommandHandler(IUserRepository userRepository, IStudentEnrollmentInClass studentEnrollmentInClass, IOrganizationRepository organizationRepository, IStudentRequestRepository studentRequestRepository) : IRequestHandler<AcceptStudentRequestCommand, Result<bool>>
{
  public async Task<Result<bool>> Handle(AcceptStudentRequestCommand request, CancellationToken cancellationToken)
  {
    var organization = await organizationRepository.GetOrganizationById(request.Dto.OrganizationId);
    if (organization == null)
    {
      return Result<bool>.Error("No organization Found");
    }

    var user = await userRepository.GetStudentByIdAsync(organization.Id, request.Dto.StudentId);
    if (user == null || user.Student == null)
    {
      return Result<bool>.Error("User Not Found");
    }

    var studentEnrollment = StudentEnrollment.Enroll(request.Dto.OrganizationId, user.Student.Id, request.Dto.ClassId);
    await studentEnrollmentInClass.AddEnrollment(studentEnrollment);
    user.Student.IsEnrollmentRequestAccepted = true;
    user.Student.IsEnrollmentInPending = false;
    await userRepository.UpdateUser(user);
    var classReq = await studentRequestRepository.DeleteRequestForEnrollment(request.Dto.OrganizationId, request.Dto.ReqId);
    if (classReq == null)
    {
      return Result<bool>.Error("Unable to accept");
    }
    await studentRequestRepository.SaveChangesInStudentRequestTable();
    return Result<bool>.Ok(true);

  }
}