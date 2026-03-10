using Mapster;
using Qec.Contract.ClassRequest.DTOs;
using QecWebApp.UI.Models.Class;

namespace QecWebApp.UI.Models.ModelMapping.StudenConfig;

public class StudenConfig : IRegister
{
  public void Register(TypeAdapterConfig config)
  {

    config.NewConfig<ClassResponseModel, RequestForClassRequest>();
  }
}