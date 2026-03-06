using Microsoft.EntityFrameworkCore;
using Qec.Domain.Entities.cs;
using Qec.Domain.Repository.IOrganizationRepository;
using Qec.Infrastructure.Persistence.Data;

namespace Qec.Infrastructure.Persistence.Repository.OrganizationRepository;

public class OrganizationRepository(ApplicationDbContext db) : IOrganizationRepository
{
  public async Task<Organization> AddOrganization(Organization organization)
  {
    await db.Organizations.AddAsync(organization);
    return organization;
  }

  public async Task<List<Organization>> GetAllOrganizations()
  {
    return await db.Organizations.ToListAsync();
  }

  public async Task<Organization?> GetOrganizationByCode(string organizationCode)
  {
    var organization = await db.Organizations.FirstOrDefaultAsync(o => o.Code == organizationCode);
    if (organization == null)
    {
      return null;
    }

    return organization;
  }

  public async Task<Organization?> GetOrganizationById(int organizationId)
  {
    var organization = await db.Organizations.FindAsync(organizationId);
    if (organization == null)
    {
      return null;
    }
    return organization;
  }

  public async Task SaveChangesInOrganizationTable()
  {
    await db.SaveChangesAsync();
  }
}