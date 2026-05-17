using MediatR;
using Qec.Application.Assessment.DTOs;
using Qec.Application.Common.Result;

public record GetAllAssignmentByClassIdQuery(int OrgnizationId, int ClassId) : IRequest<Result<List<AssessmentResponseDto>>>;