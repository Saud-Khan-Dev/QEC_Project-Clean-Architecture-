using MapsterMapper;
using MediatR;
using Qec.Application.Common.Result;
using Qec.Application.Document.DTOs;
using Qec.Domain.Enums.Roles;
using Qec.Domain.Repository.IDocumentTemplateRepository;
using Qec.Domain.Repository.IOrganizationRepository;

namespace Qec.Application.Document.Query.GetDocumentTemplate;

public class GetDocumentTemplateQueryHandler(IOrganizationRepository organizationRepository, IDocumentTemplateRepository documentTemplateRepository, IMapper mapper) : IRequestHandler<GetDocumentTemplateQuery, Result<List<DocumentTemplateResponseDto>>>
{
  public async Task<Result<List<DocumentTemplateResponseDto>>> Handle(GetDocumentTemplateQuery request, CancellationToken cancellationToken)
  {
    if (request.OrganizationId <= 0 || string.IsNullOrEmpty(request.Role))
    {
      return Result<List<DocumentTemplateResponseDto>>.Error("Inavlide Parameters");
    }
    var organization = await organizationRepository.GetOrganizationById(request.OrganizationId);
    if (organization == null)
    {
      return Result<List<DocumentTemplateResponseDto>>.Error("No Organization Found");
    }
    Enum.TryParse<Role>(request.Role, true, out var role);
    var documentTemplate = await documentTemplateRepository.GetDocumentTemplatesForSubmission(request.OrganizationId, role);
    if (documentTemplate == null)
    {
      return Result<List<DocumentTemplateResponseDto>>.Error("No Documents Required yet");
    }
    return Result<List<DocumentTemplateResponseDto>>.Ok(mapper.Map<List<DocumentTemplateResponseDto>>(documentTemplate));
  }
}



