using MediatR;
using Qec.Application.Assessment.DTOs;
using Qec.Application.Common.Result;

namespace Qec.Application.Assessment.Query.GetMcqAssessmentsForSubmission;

public record GetMcqAssessmentsForSubmissionQuery(int OrganizationId, int AssessmentId):IRequest<Result<McqAssessmentResponseDto>>;