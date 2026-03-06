using Mapster;
using Qec.Application.Organization.Command.Create;
using Qec.Contract.Organization.DTOs;

namespace Qec.WebApi.Common.Mapper.OrganizationMappingConfig;

public class OrganizationMappingConfig : IRegister
{
  public void Register(TypeAdapterConfig config)
  {
    config.NewConfig<CreateOrganizationRequest, CreateOrganizationCommand>()
      .Map(des => des.Dto, src => src);
  }
}