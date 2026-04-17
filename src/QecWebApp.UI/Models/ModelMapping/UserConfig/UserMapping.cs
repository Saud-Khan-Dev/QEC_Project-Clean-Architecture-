using Mapster;
using Qec.Contract.User.DTOs;
using QecWebApp.UI.Models.Staff;

namespace QecWebApp.UI.Models.ModelMapping.UserConfig;

public class UserMapping : IRegister
{
  public void Register(TypeAdapterConfig config)
  {
    config.NewConfig<CreateStaffFormModel, RegisterAcedamicPersonRequest>();
    config.NewConfig<UpdateUserDataModel, UpdateUserDataRequest>();

  }
}