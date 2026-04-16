using Mapster;

public class UserConfig : IRegister
{
  public void Register(TypeAdapterConfig config)
  {
    config.NewConfig<UpdateUserDataRequest, UpdateUserDataCommand>()
    .Map(des => des.UpdateInformationDto, src => src.UserData)
    .Map(des => des.UserId, src => src.UserId)
    .Map(des => des.OrganizationId, src => src.OrganizationId);


  }
}