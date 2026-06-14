using Mapster;

public class SuperAdminConfig : IRegister
{
  public void Register(TypeAdapterConfig config)
  {
    config.NewConfig<SuperAdminLoginModel, SuperAdminLoginRequest>();
  }
}