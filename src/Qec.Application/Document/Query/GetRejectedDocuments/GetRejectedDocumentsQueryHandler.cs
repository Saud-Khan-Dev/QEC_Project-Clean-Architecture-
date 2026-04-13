using MapsterMapper;
using MediatR;
using Qec.Application.Common.Result;
using Qec.Domain.Repository.IDocumentSubmittedRepository;
using Qec.Domain.Repository.IOrganizationRepository;

public class GetRejectedDocumentsQueryHandler(IOrganizationRepository organizationRepository, IDocumentSubmittedRepository documentSubmittedRepository, IMapper mapper) : IRequestHandler<GetRejectedDocumentsQuery, Result<List<RejectedDocumentResponseDto>>>
{
  public async Task<Result<List<RejectedDocumentResponseDto>>> Handle(GetRejectedDocumentsQuery request, CancellationToken cancellationToken)
  {
    if (request.OrganizationId <= 0 || request.SubmittedById <= 0)
    {
      return Result<List<RejectedDocumentResponseDto>>.Error("Invalid Parameters");
    }
    var organization = await organizationRepository.GetOrganizationById(request.OrganizationId);
    if (organization == null)
    {
      return Result<List<RejectedDocumentResponseDto>>.Error("No Organization found");
    }
    var rejectedDocuments = await documentSubmittedRepository.GetRejectedDocuments(organization.Id, request.SubmittedById);
    if (!rejectedDocuments.Any())
    {
      return Result<List<RejectedDocumentResponseDto>>.Error("No Document Rejected Yet");
    }

    return Result<List<RejectedDocumentResponseDto>>.Ok(mapper.Map<List<RejectedDocumentResponseDto>>(rejectedDocuments));
  }
}