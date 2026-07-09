using Mapster;
using Qec.Application.Document.Command.CreateDocumentTemplate;
using Qec.Application.Document.Command.SubmitReview;
using Qec.Application.Document.Command.Update.UpdateDocumentTemplate;
using Qec.Application.Document.DTOs;
using Qec.Contract.Document.DTOs;

namespace Qec.WebApi.Mapper.DocumentConfig;

public class DocumentConfig : IRegister
{
  public void Register(TypeAdapterConfig config)
  {
    config.NewConfig<CreateDocumentTemplateRequest, CreateDocumentTemplateCommand>()
      .Map(des => des.Dto, src => src);
    config.NewConfig<SubmitDocumentRequest, SubmitDocumentDto>()
      .Map(des => des, src => src);

    config.NewConfig<SubmitReviewRequest, SubmitReviewCommand>()
      .Map(des => des.Dto, src => src);
    config.NewConfig<UpdateDocumentTemplateRequest, UpdateDocumentTemplateCommand>()
  .Map(des => des.Dto, src => src);
  }
}