using Mapster;
using Qec.Application.Users.Admin.Command.CreateAdmin;
using Qec.Application.Users.Faculty.Command.CreateFaculty;
using Qec.Contract.User;
using Qec.Contract.User.DTOs;

namespace Qec.WebApi.Common.Mapper.UserMappingConfig;

public class UserMappingConfig : IRegister
{
  public void Register(TypeAdapterConfig config)
  {
    config.NewConfig<RegisterAcedamicPersonRequest, CreateCommand>()
      .Map(dest => dest.Dto, src => src);
    config.NewConfig<RegisterAcedamicPersonRequest, CreateFacultyCommand>()
    .Map(dest => dest.Dto, src => src);
  }
}