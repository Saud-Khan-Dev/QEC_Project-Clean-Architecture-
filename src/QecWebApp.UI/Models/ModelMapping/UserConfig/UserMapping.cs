using Mapster;
using Qec.Contract.User.DTOs;
using QecWebApp.UI.Models.Shared;

namespace QecWebApp.UI.Models.ModelMapping.UserConfig;

public class UserMapping : IRegister
{
  public void Register(TypeAdapterConfig config)
  {
    config.NewConfig<CreateStaffFormModel, RegisterAcedamicPersonRequest>();
  }
}