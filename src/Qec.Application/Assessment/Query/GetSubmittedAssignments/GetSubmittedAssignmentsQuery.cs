using MediatR;
using Qec.Application.Common.Result;

public record GetSubmittedAssignmentsQuery(int OrganizationId, int ClassId) : IRequest<Result<List<SubmittedAssignmentsResponseDto>>>;