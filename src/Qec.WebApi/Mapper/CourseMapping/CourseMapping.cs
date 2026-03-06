using Mapster;
using Qec.Application.Course.Command.CreateCourse;
using Qec.Application.Course.Command.UpdateCourse;
using Qec.Contract.Course.DTOs;

namespace Qec.WebApi.Common.Mapper.CourseMapping;

public class CourseMapping : IRegister
{
  public void Register(TypeAdapterConfig config)
  {
    config.NewConfig<CreateCourseRequest, CreateCourseCommand>()
      .Map(des => des.Dto, src => src);
    config.NewConfig<UpdateCourseRequest, UpdateCourseCommand>()
      .Map(des => des.Dto, src => src);
  }
}