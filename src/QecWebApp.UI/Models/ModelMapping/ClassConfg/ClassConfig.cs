using Mapster;
using Qec.Contract.Class.DTOs;
using QecWebApp.UI.Models.Class;

namespace QecWebApp.UI.Models.ModelMapping.ClassConfg;

public class ClassConfig : IRegister
{
  public void Register(TypeAdapterConfig config)
  {
    config.NewConfig<ClassModel,ClassRequest>();
  
  }
}