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
    return await db.Organizations
      .Where(o => o.IsSystemOrganization == false)
     .ToListAsync();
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

  public async Task RemoveOrganization(int organizationId)
  {

    // Step 1 - Student Assessment
    await db.StudentAssessments
        .Where(sa => sa.Assessment.Class.OrganizationId == organizationId)
        .ExecuteDeleteAsync();

    // Step 2 — Assessments
    await db.Assessments
        .Where(a => a.Class.OrganizationId == organizationId)
        .ExecuteDeleteAsync();

    // Step 3 — StudentEnrollments
    await db.StudentEnrollments
        .Where(e => e.OrganizationId == organizationId)
        .ExecuteDeleteAsync();

    // Step 4 — TeachingAssignments
    await db.TeachingAssignments
        .Where(ta => ta.OrganizationId == organizationId)
        .ExecuteDeleteAsync();

    // Step 5 — Faculties
    await db.Faculties
        .Where(f => f.User.OrganizationId == organizationId)
        .ExecuteDeleteAsync();

    // Step 6 — Classes
    await db.Classes
        .Where(c => c.OrganizationId == organizationId)
        .ExecuteDeleteAsync();

    // Step 7 — Finally the Organization itself
    await db.Organizations
        .Where(o => o.Id == organizationId)
        .ExecuteDeleteAsync();
  }

  public async Task SaveChangesInOrganizationTable()
  {
    await db.SaveChangesAsync();
  }
}