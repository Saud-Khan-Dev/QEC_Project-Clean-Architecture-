using Qec.Domain.Entities.cs;

namespace Qec.Domain.Repository.IClassRepository
{
  public interface IClassRepository
  {
    Task<Class> AddClass(Class classReq);
    Task<Class?> GetClassById(int organizationId, int classId);
    Task<Class?> UpdateClass(int organizationId, int classId, Class classReq);
    Task<int?> DeleteClass(int organizationId, int classId);
  }
}