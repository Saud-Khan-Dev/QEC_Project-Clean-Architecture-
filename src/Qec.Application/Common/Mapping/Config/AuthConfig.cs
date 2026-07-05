using Mapster;
using Qec.Domain.Entities.cs;

public class AuthConfig : IRegister
{
  public void Register(TypeAdapterConfig config)
  {
    config.NewConfig<User,ForgetPasswordResponseDto>();
  }
}