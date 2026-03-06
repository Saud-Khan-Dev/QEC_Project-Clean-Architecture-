using Mapster;
using Qec.Application.Users.Student.Command.CreateAccount;
using Qec.Application.Users.Student.Query.LoginQuery;
using Qec.Contract.User.DTOs;

namespace Qec.WebApi.Mapper.StudentMappingConfig;

public class StudentMappingConfig : IRegister
{
  public void Register(TypeAdapterConfig config)
  {
    config.NewConfig<StudentCreateAccountRequest, CreateAccountCommand>()
      .Map(des => des.Dto, src => src);
    config.NewConfig<StudentLoginRequest, LoginQuery>()
     .Map(des => des.Dto, src => src);
  }
}