using Mapster;
using Qec.Application.Assessment.DTOs;

namespace Qec.Application.Common.Mapping.Config;

public class AssessmentConfig : IRegister
{
  public void Register(TypeAdapterConfig config)
  {
    config.NewConfig<Domain.Entities.cs.Assessment, AssessmentResponseDto>();
  }
}