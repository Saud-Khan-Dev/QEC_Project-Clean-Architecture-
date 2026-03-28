using MediatR;
using Qec.Application.Common.Result;
using Qec.Application.Document.DTOs;

namespace Qec.Application.Document.Query.GetSubmittedDocumentsForReview;

public record GetSubmittedDocumentsForReviewQuery(int OrganizationId,int DocumentTemplateId):IRequest<Result<SubmittedDocsForReviewDto>>;