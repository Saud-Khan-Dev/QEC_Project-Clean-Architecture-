using MediatR;
using Qec.Application.Common.Result;
using Qec.Domain.Repository.IAddressRepository;

namespace Qec.Application.Address.Command.AddAddress;

public class AddAddressCommandHandler(IAddressRepository addressRepository) : IRequestHandler<AddAddressCommand, Result<bool>>
{
  public async Task<Result<bool>> Handle(AddAddressCommand request, CancellationToken cancellationToken)
  {
    var address = new Domain.Entities.cs.Address(request.Dto.City, request.Dto.Country, request.Dto.StreetNo, request.Dto.OrganizationId);
    var add= await addressRepository.AddAddress(address);
    if (!add)
    {
      return Result<bool>.Error("Already Address Added");
    }
    await addressRepository.SaveChangesInAddressTable();
    return Result<bool>.Ok(true);

  }
}