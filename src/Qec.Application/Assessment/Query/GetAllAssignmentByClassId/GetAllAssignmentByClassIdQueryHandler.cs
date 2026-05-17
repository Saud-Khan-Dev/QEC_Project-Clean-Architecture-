using MapsterMapper;
using MediatR;
using Qec.Application.Assessment.DTOs;
using Qec.Application.Common.Result;
using Qec.Domain.Repository.IAssessmentRepository;
using Qec.Domain.Repository.IClassRepository;
using Qec.Domain.Repository.IOrganizationRepository;

public class GetAllAssignmentByClassIdQueryHandler(IOrganizationRepository organizationRepository, IAssessmentRepository assessmentRepository, IClassRepository classRepository, IMapper mapper) : IRequestHandler<GetAllAssignmentByClassIdQuery, Result<List<AssessmentResponseDto>>>
{
  public async Task<Result<List<AssessmentResponseDto>>> Handle(GetAllAssignmentByClassIdQuery request, CancellationToken cancellationToken)
  {
    if (request.OrgnizationId <= 0 || request.ClassId <= 0)
    {
      return Result<List<AssessmentResponseDto>>.Error("Invalid Parameters");
    }

    var organization = await organizationRepository.GetOrganizationById(request.OrgnizationId);
    if (organization == null)
    {
      return Result<List<AssessmentResponseDto>>.Error("No Organization Found");
    }

    var classEntity = await classRepository.GetClassById(organization.Id, request.ClassId);
    if (classEntity == null)
    {
      return Result<List<AssessmentResponseDto>>.Error("No Class Found");
    }

    var assignments = await assessmentRepository.GetAllAssignmentsByClassId(organization.Id, classEntity.Id);
    if (!assignments.Any())
    {
      return Result<List<AssessmentResponseDto>>.Error("No Assignments Uploaded yet");
    }
    return Result<List<AssessmentResponseDto>>.Ok(mapper.Map<List<AssessmentResponseDto>>(assignments));
  }
}