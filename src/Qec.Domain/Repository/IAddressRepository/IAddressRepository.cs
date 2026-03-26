using Qec.Domain.Entities.cs;

namespace Qec.Domain.Repository.IAddressRepository;

public interface IAddressRepository
{
    Task<bool> AddAddress(Address address);
    Task<Address?> GetAddressByOrgAndId(int organizationId, int addressId);
    Task<Address?> GetAddressByOrgId(int organizationId);
    Task SaveChangesInAddressTable();
}