using Qec.Domain.Entities.cs;

namespace Qec.Domain.Repository.IOrganizationRepository;

public interface IOrganizationRepository
{
  Task<Organization> AddOrganization(Organization organization);
  Task<Organization?> GetOrganizationByCode(string organizationCode);
  Task<Organization?> GetOrganizationById(int organizationId);
  Task<List<Organization>> GetAllOrganizations();
  Task RemoveOrganization(int organizationId);
  Task SaveChangesInOrganizationTable();

}