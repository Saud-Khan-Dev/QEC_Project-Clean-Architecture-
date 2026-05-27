using MediatR;
using Qec.Application.Common.Result;
using Qec.Domain.Repository.IAddressRepository;

namespace Qec.Application.Address.Command.Update;

public class UpdateAddressCommandHandler(IAddressRepository addressRepository, ICacheService cacheService) : IRequestHandler<UpdateAddressCommand, Result<bool>>
{
    public async Task<Result<bool>> Handle(UpdateAddressCommand request, CancellationToken cancellationToken)
    {
        var address = await addressRepository
         .GetAddressByOrgAndId(request.Dto.OrganizationId, request.Dto.Id);

        if (address == null)
        {
            return Result<bool>.Error("Address not found");
        }

        address.City = request.Dto.City;
        address.Country = request.Dto.Country;
        address.StreetNo = request.Dto.StreetNo;
        var cacheKey = $"address:{request.Dto.OrganizationId}:address";
        await cacheService.RemoveAsync(cacheKey,cancellationToken);
        await addressRepository.SaveChangesInAddressTable();
        return Result<bool>.Ok(true);
    }
}