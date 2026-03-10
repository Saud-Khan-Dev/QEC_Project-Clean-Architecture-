using MediatR;
using Qec.Application.Common.Result;
using Qec.Domain.Repository.IOrganizationRepository;
using Qec.Domain.Repository.ITeachingAssignmentsRepository;

namespace Qec.Application.Users.Faculty.Command.RemoveTheAssignedCourseToClass;

public class RemoveTheAssignedCourseToClassCommandHandler(IOrganizationRepository organizationRepository, ITeachingAssignmentsRepository teachingAssignmentsRepository) : IRequestHandler<RemoveTheAssignedCourseToClassCommand, Result<bool>>
{
  public async Task<Result<bool>> Handle(RemoveTheAssignedCourseToClassCommand request, CancellationToken cancellationToken)
  {
    var organization = await organizationRepository.GetOrganizationById(request.OrganizationId);
    if (organization == null)
    {
      return Result<bool>.Error("No Organization found");
    }

    var assignment = await teachingAssignmentsRepository.RemoveTheAssignment(organization.Id, request.AssignmentId);
    if (!assignment)
    {
      return Result<bool>.Error("Not found");
    }

    await teachingAssignmentsRepository.SaveChangesInTeachingAssignmentTable();
    return Result<bool>.Ok(true);
  }
}