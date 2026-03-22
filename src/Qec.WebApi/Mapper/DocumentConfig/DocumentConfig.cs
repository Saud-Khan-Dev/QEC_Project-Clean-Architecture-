using Mapster;
using Qec.Application.Document.Command.CreateDocumentTemplate;
using Qec.Contract.Document.DTOs;

namespace Qec.WebApi.Mapper.DocumentConfig;

public class DocumentConfig : IRegister
{
  public void Register(TypeAdapterConfig config)
  {
    config.NewConfig<CreateDocumentTemplateRequest, CreateDocumentTemplateCommand>()
      .Map(des => des.Dto, src => src);
  }
}