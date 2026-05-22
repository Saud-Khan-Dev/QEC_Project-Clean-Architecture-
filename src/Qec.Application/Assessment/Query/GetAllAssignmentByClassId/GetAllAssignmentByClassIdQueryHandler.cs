using MapsterMapper;
using MediatR;
using Qec.Application.Assessment.DTOs;
using Qec.Application.Common.Result;
using Qec.Domain.Repository.IAssessmentRepository;
using Qec.Domain.Repository.IClassRepository;
using Qec.Domain.Repository.IOrganizationRepository;

public class GetAllAssignmentByClassIdQueryHandler(IOrganizationRepository organizationRepository, IClassRepository classRepository, IMapper mapper, IAssignmentTemplateRepository assignmentTemplateRepository) : IRequestHandler<GetAllAssignmentByClassIdQuery, Result<List<AssignmentResponseDto>>>
{
  public async Task<Result<List<AssignmentResponseDto>>> Handle(GetAllAssignmentByClassIdQuery request, CancellationToken cancellationToken)
  {
    if (request.OrgnizationId <= 0 || request.ClassId <= 0)
    {
      return Result<List<AssignmentResponseDto>>.Error("Invalid Parameters");
    }

    var organization = await organizationRepository.GetOrganizationById(request.OrgnizationId);
    if (organization == null)
    {
      return Result<List<AssignmentResponseDto>>.Error("No Organization Found");
    }

    var classEntity = await classRepository.GetClassById(organization.Id, request.ClassId);
    if (classEntity == null)
    {
      return Result<List<AssignmentResponseDto>>.Error("No Class Found");
    }

    var assignments = await assignmentTemplateRepository.GetAssignmentTemplates(organization.Id, classEntity.Id);
    if (!assignments.Any())
    {
      return Result<List<AssignmentResponseDto>>.Error("No Assignments Uploaded yet");
    }
    return Result<List<AssignmentResponseDto>>.Ok(mapper.Map<List<AssignmentResponseDto>>(assignments));
  }
}