using MapsterMapper;
using MediatR;
using Qec.Application.Common.Result;
using Qec.Application.Document.DTOs;
using Qec.Domain.Repository.IDocumentTemplateRepository;
using Qec.Domain.Repository.IOrganizationRepository;

namespace Qec.Application.Document.Query.GetSingleDocumentTemplateById;

public class GetSingleDocumentTemplateByIdQueryHandler(IOrganizationRepository organizationRepository, IDocumentTemplateRepository documentTemplateRepository, IMapper mapper) : IRequestHandler<GetSingleDocumentTemplateByIdQuery, Result<DocumentTemplateResponseDto>>
{
  public async Task<Result<DocumentTemplateResponseDto>> Handle(GetSingleDocumentTemplateByIdQuery request, CancellationToken cancellationToken)
  {
    if (request.OrganizationId <= 0 || request.DocumentTemplateId <= 0)
    {
      return Result<DocumentTemplateResponseDto>.Error("Invalid Parameters");
    }

    var organization = await organizationRepository.GetOrganizationById(request.OrganizationId);
    if (organization == null)
    {
      return Result<DocumentTemplateResponseDto>.Error("No Organization Found");
    }

    var documentTemplate = await documentTemplateRepository.GetDocumentTemplateWithKeywords(organization.Id, request.DocumentTemplateId);

    if (documentTemplate == null)
    {
      return Result<DocumentTemplateResponseDto>.Error("No Document Template Found");
    }

    return Result<DocumentTemplateResponseDto>.Ok(mapper.Map<DocumentTemplateResponseDto>(documentTemplate));
  }
}