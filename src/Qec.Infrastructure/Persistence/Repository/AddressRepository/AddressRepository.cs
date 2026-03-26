using Microsoft.EntityFrameworkCore;
using Qec.Domain.Entities.cs;
using Qec.Domain.Repository.IAddressRepository;
using Qec.Infrastructure.Persistence.Data;

namespace Qec.Infrastructure.Persistence.Repository.AddressRepository;

public class AddressRepository(ApplicationDbContext db) : IAddressRepository
{
    public async Task<bool> AddAddress(Address address)
    {
        var isExistAddress= await db.Addresses
            .FirstOrDefaultAsync(a => a.OrganizationId == address.OrganizationId);

        if (isExistAddress==null)
        {
            await db.Addresses.AddAsync(address);
            return true;
        }

        return false;
    }

    public async Task<Address?> GetAddressByOrgAndId(int organizationId, int id)
    {
        return await db.Addresses
            .FirstOrDefaultAsync(a => a.OrganizationId == organizationId && a.Id == id);
    }
    public async Task SaveChangesInAddressTable()
    {
        await db.SaveChangesAsync();
    }

    public async Task<Address?> GetAddressByOrgId(int organizationId)
    {
        return await db.Addresses.FirstOrDefaultAsync(a => a.OrganizationId == organizationId );
    }
}