using Mapster;
using Qec.Application.StudyMaterial.DTOs;

namespace Qec.Application.Common.Mapping.Config;

public class StudyMaterialConfig : IRegister
{
  public void Register(TypeAdapterConfig config)
  {
    config.NewConfig<Domain.Entities.cs.StudyMaterial, StudyMaterialDto>();
  }
}