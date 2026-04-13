using Mapster;
using Qec.Application.Document.DTOs;
using Qec.Domain.Entities.cs;

namespace Qec.Application.Common.Mapping.Config;

public class DocumentConfig : IRegister
{
  public void Register(TypeAdapterConfig config)
  {
    config.NewConfig<DocumentTemplate, DocumentTemplateResponseDto>();
    config.NewConfig<DocumentTemplate, SubmittedDocsForReviewDto>();
    config.NewConfig<DocumentSubmitted, RejectedDocumentResponseDto>();
  }
}