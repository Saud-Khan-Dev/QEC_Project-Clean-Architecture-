using Mapster;
using Qec.Application.Address.Command.AddAddress;
using Qec.Application.Address.Command.Update;
using Qec.Contract.Address.DTOs;

namespace Qec.WebApi.Mapper.AddressConfig;

public class AddressConfig : IRegister
{
  public void Register(TypeAdapterConfig config)
  {
    config.NewConfig<AddressRequest, AddAddressCommand>()
    .Map(des => des.Dto, src => src);
    config.NewConfig<UpdateAddressRequest, UpdateAddressCommand>()
    .Map(des => des.Dto, src => src);
  }
}