using MapsterMapper;
using MediatR;
using Qec.Application.Common.Result;
using Qec.Application.Document.DTOs;
using Qec.Domain.Repository.IDocumentTemplateRepository;
using Qec.Domain.Repository.IOrganizationRepository;

namespace Qec.Application.Document.Query.GetSubmittedDocumentsForReview;

public class GetSubmittedDocumentsForReviewQueryHandler(IOrganizationRepository organizationRepository, IDocumentTemplateRepository documentTemplateRepository, IMapper mapper) : IRequestHandler<GetSubmittedDocumentsForReviewQuery, Result<SubmittedDocsForReviewDto>>
{
  public async Task<Result<SubmittedDocsForReviewDto>> Handle(GetSubmittedDocumentsForReviewQuery request, CancellationToken cancellationToken)
  {

    if (request.OrganizationId <= 0 || request.DocumentTemplateId <= 0)
    {
      return Result<SubmittedDocsForReviewDto>.Error("Invalid parameters");
    }

    var organization = await organizationRepository.GetOrganizationById(request.OrganizationId);
    if (organization == null)
    {
      return Result<SubmittedDocsForReviewDto>.Error("No Organization Found");
    }


    var submittedDocs = await documentTemplateRepository.GetDocumentTemplate(organization.Id, request.DocumentTemplateId);

    if (submittedDocs == null)
    {
      return Result<SubmittedDocsForReviewDto>.Error("No Documents Submitted yet");
    }

    return Result<SubmittedDocsForReviewDto>.Ok(mapper.Map<SubmittedDocsForReviewDto>(submittedDocs));
  }
}