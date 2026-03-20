using Mapster;
using Qec.Application.Assessment.DTOs;
using Qec.Domain.Entities.cs;

namespace Qec.Application.Common.Mapping.Config;

public class McqAssessmentConfig : IRegister
{
  public void Register(TypeAdapterConfig config)
  {
    config.NewConfig<McqAssessmentOnline, McqAssessmentResponseDto>();
  }
}