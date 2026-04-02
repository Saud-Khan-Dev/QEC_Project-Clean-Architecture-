using Mapster;
using Qec.Application.StudyMaterial.DTOs;
using Qec.Contract.StudyMaterial.DTOs;

namespace Qec.WebApi.Mapper.StudyMaterialConfig;

public class StudyMaterialConfig : IRegister

{
  public void Register(TypeAdapterConfig config)
  {
    config.NewConfig<CreateStudyMaterialRequest, CreateStudyMaterialDto>()
      .Map(des => des, src => src);
    config.NewConfig<StudyMaterialRequest, StudyMaterialDto>()
  .Map(des => des, src => src);
  }
}