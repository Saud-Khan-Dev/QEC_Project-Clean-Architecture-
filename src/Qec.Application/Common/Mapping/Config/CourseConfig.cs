using Mapster;
using Qec.Application.Course.DTOs;

namespace Qec.Application.Common.Mapping.Config;

public class CourseConfig : IRegister
{
  public void Register(TypeAdapterConfig config)
  {
    config.NewConfig<Domain.Entities.cs.Course, CourseResponseDto>();
  }
}