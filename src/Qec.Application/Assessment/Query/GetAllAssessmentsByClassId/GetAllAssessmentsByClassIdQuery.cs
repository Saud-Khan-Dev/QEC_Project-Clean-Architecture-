using MediatR;
using Qec.Application.Assessment.DTOs;
using Qec.Application.Common.Result;

namespace Qec.Application.Assessment.Query.GetAllAssessmentsByClassId;

public record GetAllAssessmentsByClassIdQuery(int OrganizationId, int ClassId):IRequest<Result<List<AssessmentResponseDto>>>;