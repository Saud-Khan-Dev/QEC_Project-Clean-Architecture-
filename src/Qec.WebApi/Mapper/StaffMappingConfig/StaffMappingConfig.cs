using Mapster;
using Qec.Application.Users.Admin.Command.CreateAdmin;
using Qec.Application.Users.Admin.Command.CreateFaculty;
using Qec.Application.Users.Common.StaffLoginQuery;
using Qec.Contract.User.DTOs;

namespace Qec.WebApi.Mapper.StaffMappingConfig;

public class StaffMappingConfig : IRegister
{
  public void Register(TypeAdapterConfig config)
  {
    config.NewConfig<RegisterAcedamicPersonRequest, CreateCommand>()
      .Map(dest => dest.Dto, src => src);
    config.NewConfig<RegisterAcedamicPersonRequest, CreateFacultyCommand>()
      .Map(dest => dest.Dto, src => src);
    config.NewConfig<StaffLoginRequest,StaffLoginQuery>()
      .Map(dest => dest.Dto, src => src);
    ;
  }
}