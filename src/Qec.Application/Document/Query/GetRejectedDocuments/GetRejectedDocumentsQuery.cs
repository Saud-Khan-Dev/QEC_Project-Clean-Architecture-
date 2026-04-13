using MediatR;
using Qec.Application.Common.Result;

public record GetRejectedDocumentsQuery(int OrganizationId, int SubmittedById) : IRequest<Result<List<RejectedDocumentResponseDto>>>;