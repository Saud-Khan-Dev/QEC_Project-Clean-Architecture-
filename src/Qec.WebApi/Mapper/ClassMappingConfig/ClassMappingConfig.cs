using Mapster;
using Qec.Application.Class.Command.Create;
using Qec.Application.Class.DTOs;
using Qec.Contract.Class.DTOs;

namespace Qec.WebApi.Common.Mapper.ClassMappingConfig;

public class ClassMappingConfig : IRegister
{
  public void Register(TypeAdapterConfig config)
  {
    config.NewConfig<ClassRequest, CreateClassCommand>()
      .Map(des => des.Dto, src => src);

    config.NewConfig<ClassRequest, ClassDto>()
      .Map(des => des, src => src);
  }
}