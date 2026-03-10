using Mapster;
using Qec.Application.Users.Faculty.Command.AssignCourseToClass;
using Qec.Contract.User.DTOs;

namespace Qec.WebApi.Mapper.FacultyMappingConfig;

public class FacultyMappingConfig : IRegister
{
  public void Register(TypeAdapterConfig config)
  {
    config.NewConfig<AssignCourseToClassRequest, AssignCourseToClassCommand>()
      .Map(des => des.Dto, src => src);
  }
}