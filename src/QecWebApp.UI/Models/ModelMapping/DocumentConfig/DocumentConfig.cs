using Mapster;
using Qec.Contract.Document.DTOs;
using QecWebApp.UI.Models.Document;

namespace QecWebApp.UI.Models.ModelMapping.DocumentConfig;

public class DocumentConfig : IRegister
{
  public void Register(TypeAdapterConfig config)
  {
    config.NewConfig<CreateDocumentTemplateModel, CreateDocumentTemplateRequest>();
    config.NewConfig<SubmitDocumentModel, SubmitDocumentRequest>();
    config.NewConfig<SubmitReviewModel, SubmitReviewRequest>();
    config.NewConfig<UpdateDocumentTemplateModel, UpdateDocumentTemplateRequest>();



  }
}