using Mapster;
using Qec.Application.Course.DTOs;
using Qec.Domain.Entities.cs;

namespace Qec.Application.Common.Mapping.Config;

public class CourseConfig : IRegister
{
  public void Register(TypeAdapterConfig config)
  {
    config.NewConfig<Domain.Entities.cs.Course, CourseResponseDto>();
    config.NewConfig<TeachingAssignment, CourseResponseDto>()
      .Map(des => des, src => src.Course);
  }
}