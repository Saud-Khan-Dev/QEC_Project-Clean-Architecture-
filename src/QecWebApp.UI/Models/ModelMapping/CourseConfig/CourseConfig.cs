using Mapster;
using Qec.Contract.Course.DTOs;
using QecWebApp.UI.Models.Course;

namespace QecWebApp.UI.Models.ModelMapping.CourseConfig;

public class CourseConfig : IRegister
{
  public void Register(TypeAdapterConfig config)
  {
    config.NewConfig<CreateCourseModel, CreateCourseRequest>();
    config.NewConfig<UpdateCourseModel, UpdateCourseRequest>();
    config.NewConfig<CourseResponseModel, CreateCourseModel>();


  }
}