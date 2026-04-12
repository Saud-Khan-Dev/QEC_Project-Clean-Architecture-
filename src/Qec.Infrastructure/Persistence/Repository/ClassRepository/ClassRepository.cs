using Microsoft.EntityFrameworkCore;
using Qec.Domain.Entities.cs;
using Qec.Domain.Repository.IClassRepository;
using Qec.Infrastructure.Persistence.Data;

namespace Qec.Infrastructure.Persistence.Repository.ClassRepository;

public class ClassRepository(ApplicationDbContext db) : IClassRepository
{
  public async Task<Class> AddClass(Class classReq)
  {
    var newClass = await db.Classes.AddAsync(classReq);
    return newClass.Entity;
  }

  public async Task<bool> DeleteClass(int organizationId, int classId)
  {

    var isClassExits = await db.Classes.FirstOrDefaultAsync(c => c.Id == classId && c.OrganizationId == organizationId);

    if (isClassExits == null)
    {
      return false;
    }

    db.Classes.Remove(isClassExits);
    return true;

  }

  public async Task<List<Class>> GetAllClassesByFacultyId(int organizationId, int facultyId)
  {
    return await db.Classes.Where(c => c.CreatedById == facultyId && c.OrganizationId == organizationId).ToListAsync();
  }

  public async Task<List<Class>> GetAllClassesByOrgId(int organizationId)
  {
    return await db.Classes.Where(c => c.OrganizationId == organizationId).ToListAsync();
  }

  public async Task<Class?> GetClassById(int organizationId, int classId)
  {
    var isClassExist = await db.Classes.Include(c=>c.StudyMaterials).FirstOrDefaultAsync(c => c.Id == classId && c.OrganizationId == organizationId);
    if (isClassExist == null)
    {
      return null;
    }

    return isClassExist;
  }

  public async Task SaveChangesInClassTable()
  {
    await db.SaveChangesAsync();
  }

  public async Task<Class?> UpdateClass(int organizationId, int classId, Class classReq)
  {
    var isClassExist = await db.Classes.FirstOrDefaultAsync(c => c.Id == classId && c.OrganizationId == organizationId);
    Console.WriteLine(isClassExist);
    if (isClassExist == null)
    {
      return null;
    }

    isClassExist.ClassName = classReq.ClassName;
    return isClassExist;

  }
}