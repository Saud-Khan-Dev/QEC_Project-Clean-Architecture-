using System.Reflection.Metadata.Ecma335;
using MapsterMapper;
using MediatR;
using Qec.Application.Common.Result;
using Qec.Domain.Repository.IClassRepository;
using Qec.Domain.Repository.IOrganizationRepository;

public class GetSubmittedAssignmentsQueryHandler(IOrganizationRepository organizationRepository, IClassRepository classRepository, IAssignmentSubmissionRepository assignmentSubmissionRepository, IMapper mapper) : IRequestHandler<GetSubmittedAssignmentsQuery, Result<List<SubmittedAssignmentsResponseDto>>>
{
  public async Task<Result<List<SubmittedAssignmentsResponseDto>>> Handle(GetSubmittedAssignmentsQuery request, CancellationToken cancellationToken)
  {
    if (request.OrganizationId <= 0 || request.ClassId <= 0)
    {
      throw new InvalidOperationException("Invalid Parameter");
    }

    var organization = await organizationRepository.GetOrganizationById(request.OrganizationId);
    if (organization == null)
    {
      return Result<List<SubmittedAssignmentsResponseDto>>.Error("No Organization Found");
    }

    var classEntity = await classRepository.GetClassById(organization.Id, request.ClassId);
    if (classEntity == null)
    {
      return Result<List<SubmittedAssignmentsResponseDto>>.Error("No Class Found");
    }

    var submittedAssignments = await assignmentSubmissionRepository.GetSubmittedAssignments(organization.Id, classEntity.Id);
    if (!submittedAssignments.Any())
    {
      return Result<List<SubmittedAssignmentsResponseDto>>.Error("No Assignments Uploaded yet");
    }
    return Result<List<SubmittedAssignmentsResponseDto>>.Ok(mapper.Map<List<SubmittedAssignmentsResponseDto>>(submittedAssignments));
  }
}