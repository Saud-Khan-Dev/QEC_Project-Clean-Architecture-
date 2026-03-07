using Mapster;
using Qec.Application.Users.Student.DTOs;
using Qec.Domain.Entities.cs;

namespace Qec.Application.Common.Mapping.Config;

public class ClassRequestConfigs : IRegister
{
  public void Register(TypeAdapterConfig config)
  {
    config.NewConfig<RequestForClassDto, StudentRequest>();
    config.NewConfig<RequestForClassResponseDto, StudentRequest>();

  }
}