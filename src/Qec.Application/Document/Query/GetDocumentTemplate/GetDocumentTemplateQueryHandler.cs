using MapsterMapper;
using MediatR;
using Qec.Application.Common.Result;
using Qec.Application.Document.DTOs;
using Qec.Domain.Enums.Roles;
using Qec.Domain.Repository.IDocumentTemplateRepository;

namespace Qec.Application.Document.Query.GetDocumentTemplate;

public class GetDocumentTemplateQueryHandler(IDocumentTemplateRepository documentTemplateRepository, IMapper mapper) : IRequestHandler<GetDocumentTemplateQuery, Result<DocumentTemplateResponseDto>>
{
  public async Task<Result<DocumentTemplateResponseDto>> Handle(GetDocumentTemplateQuery request, CancellationToken cancellationToken)
  {
    //Get Role From Token

    var documentTemplate = await documentTemplateRepository.GetDocumentTemplatesForSubmission(request.OrganizationId, Role.Student);
    if (documentTemplate == null)
    {
      return Result<DocumentTemplateResponseDto>.Error("No Documents Required yet");
    }
    return Result<DocumentTemplateResponseDto>.Ok(mapper.Map<DocumentTemplateResponseDto>(documentTemplate));
  }
}