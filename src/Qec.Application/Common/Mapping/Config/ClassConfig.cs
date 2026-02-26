using Mapster;
using Qec.Application.Class.DTOs;

namespace Qec.Application.Common.Mapping.Config;

public class ClassConfig : IRegister
{
  public void Register(TypeAdapterConfig config)
  {

    config.NewConfig<Domain.Entities.cs.Class, ClassResponseDto>();
  }
}