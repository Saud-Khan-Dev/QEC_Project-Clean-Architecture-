using Mapster;

public class SuperAdminConfig : IRegister
{
  public void Register(TypeAdapterConfig config)
  {
    config.NewConfig<SuperAdminLoginRequest, SuperAdminLoginQuery>()
    .Map(des => des.Dto, src => src);
  }
}