using MapsterMapper;
using MediatR;
using Qec.Application.Assessment.DTOs;
using Qec.Application.Common.Result;
using Qec.Domain.Repository.IAssessmentRepository;
using Qec.Domain.Repository.IClassRepository;
using Qec.Domain.Repository.IOrganizationRepository;

namespace Qec.Application.Assessment.Query.GetAllAssessmentsByClassId;

public class GetAllAssessmentsByClassIdQueryHandler(IOrganizationRepository organizationRepository, IClassRepository classRepository,IAssessmentRepository assessmentRepository, IMapper mapper) : IRequestHandler<GetAllAssessmentsByClassIdQuery, Result<List<AssessmentResponseDto>>>
{
  public async Task<Result<List<AssessmentResponseDto>>> Handle(GetAllAssessmentsByClassIdQuery request, CancellationToken cancellationToken)
  {
    if (request.OrganizationId <= 0 || request.ClassId <= 0)
    {
      return Result<List<AssessmentResponseDto>>.Error("Invalid Parameters");
    }

    var organization = await organizationRepository.GetOrganizationById(request.OrganizationId);
    if (organization == null)
    {
      return Result<List<AssessmentResponseDto>>.Error("No organization found");
    }

    var classId = await classRepository.GetClassById(organization.Id, request.ClassId);
    if (classId == null)
    {
      return Result<List<AssessmentResponseDto>>.Error("No class found");
    }

    var assessments = await assessmentRepository.GetAllAssessmentsByClassId(organization.Id, classId.Id);

    var result = mapper.Map<List<AssessmentResponseDto>>(assessments);
    return Result<List<AssessmentResponseDto>>.Ok(result);
  }
}