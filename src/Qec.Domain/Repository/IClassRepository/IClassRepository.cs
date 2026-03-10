using Qec.Domain.Entities.cs;

namespace Qec.Domain.Repository.IClassRepository
{
  public interface IClassRepository
  {
    Task<Class> AddClass(Class classReq);
    Task<Class?> GetClassById(int organizationId, int classId);
    Task<List<Class>> GetAllClassesByFacultyId(int organizationId, int facultyId);
    Task<List<Class>> GetAllClassesByOrgId(int organizationId);

    Task<Class?> UpdateClass(int organizationId, int classId, Class classReq);
    Task<bool> DeleteClass(int organizationId, int classId);
    Task SaveChangesInClassTable();
  }
}