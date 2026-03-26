using Mapster;
using Qec.Application.Address.DTO;

namespace Qec.Application.Common.Mapping.Config;

public class AddressConfig : IRegister
{
  public void Register(TypeAdapterConfig config)
  {
    config.NewConfig<Domain.Entities.cs.Address, AddressResponseDto>();
  }
}