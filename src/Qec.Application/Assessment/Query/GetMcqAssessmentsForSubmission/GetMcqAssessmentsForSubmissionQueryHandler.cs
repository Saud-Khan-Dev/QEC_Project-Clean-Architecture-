using MapsterMapper;
using MediatR;
using Qec.Application.Assessment.DTOs;
using Qec.Application.Common.Result;
using Qec.Domain.Repository.IMcqAssessmentOnlineRepository;
using Qec.Domain.Repository.IOrganizationRepository;

namespace Qec.Application.Assessment.Query.GetMcqAssessmentsForSubmission;

public class GetMcqAssessmentsForSubmissionQueryHandler(IOrganizationRepository organizationRepository, IMcqAssessmentOnlineRepository mcqAssessmentOnlineRepository, IMapper mapper) : IRequestHandler<GetMcqAssessmentsForSubmissionQuery, Result<McqAssessmentResponseDto>>
{
  public async Task<Result<McqAssessmentResponseDto>> Handle(GetMcqAssessmentsForSubmissionQuery request, CancellationToken cancellationToken)
  {
    if (request.OrganizationId <= 0 || request.AssessmentId <= 0)
    {
      return Result<McqAssessmentResponseDto>.Error("Invalid Parameters");
    }

    var organization = await organizationRepository.GetOrganizationById(request.OrganizationId);
    if (organization == null)
    {
      return Result<McqAssessmentResponseDto>.Error("No Organization Found");
    }

    var mcqAssessment = await mcqAssessmentOnlineRepository.GetMcqAssessment(organization.Id, request.AssessmentId);

    if (mcqAssessment == null)
    {
      return Result<McqAssessmentResponseDto>.Error("No Assessment are uploaded yet");
    }
    var result = mapper.Map<McqAssessmentResponseDto>(mcqAssessment);
    return Result<McqAssessmentResponseDto>.Ok(result);
  }
}