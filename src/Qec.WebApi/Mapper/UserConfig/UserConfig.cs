using Mapster;

public class UserConfig : IRegister
{
  public void Register(TypeAdapterConfig config)
  {
    config.NewConfig<UpdateUserDataRequest, UpdateUserDataDto>();
  }
}