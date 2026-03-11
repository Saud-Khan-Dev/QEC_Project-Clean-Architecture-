using Mapster;
using Qec.Application.Users.Faculty.DTOs;
using Qec.Domain.Entities.cs;

namespace Qec.Application.Common.Mapping.Config;

public class StudenConfig : IRegister
{
  public void Register(TypeAdapterConfig config)
  {
    config.NewConfig<StudentEnrollment, EnrolledStudentDto>()
      .Map(des => des.Id, src => src.Id)
      .Map(des => des.StudentId, src => src.Student.Id)
      .Map(des => des.StudentName, src => src.Student.User.Name);
  }
}