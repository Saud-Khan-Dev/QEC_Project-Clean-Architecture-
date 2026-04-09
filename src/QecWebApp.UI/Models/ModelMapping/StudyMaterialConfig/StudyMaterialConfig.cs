using Mapster;
using Qec.Contract.StudyMaterial.DTOs;
using QecWebApp.UI.Models.StudyMaterial;

namespace QecWebApp.UI.Models.ModelMapping.StudyMaterialConfig;

public class StudyMaterialConfig : IRegister
{
  public void Register(TypeAdapterConfig config)
  {
    config.NewConfig<CreateStudyMaterialModel, CreateStudyMaterialRequest>();
    config.NewConfig<StudyMaterialModel, StudyMaterialRequest>();


  }
}