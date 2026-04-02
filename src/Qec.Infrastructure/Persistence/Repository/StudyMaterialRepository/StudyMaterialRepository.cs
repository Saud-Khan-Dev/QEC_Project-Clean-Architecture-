using Microsoft.EntityFrameworkCore;
using Qec.Domain.Entities.cs;
using Qec.Domain.Repository.IStudyMaterialRepository;
using Qec.Infrastructure.Persistence.Data;

namespace Qec.Infrastructure.Persistence.Repository.StudyMaterialRepository;

public class StudyMaterialRepository(ApplicationDbContext db) : IStudyMaterialRepository
{
  public async Task<List<StudyMaterial>> GetAllStudyMaterialAsync(int classId, int organizationId)
  {
    return await db.StudyMaterials.Where(s => s.ClassId == classId && s.Class.OrganizationId == organizationId)
      .ToListAsync();
  }

  public async Task<StudyMaterial?> GetStudyMaterialAsync(int classId, int organizationId, int studyMaterialId)
  {
    return await db.StudyMaterials.FirstOrDefaultAsync(
    s => s.Id == studyMaterialId
    && s.ClassId == classId
    && s.Class.OrganizationId == organizationId
    );
  }

  public async Task<bool> RemoveStudyMaterialAsync(int classId, int organizationId, int studyMaterialId)
  {
    var sm = await db.StudyMaterials.FirstOrDefaultAsync(
      s => s.Id == studyMaterialId
      && s.ClassId == classId
      && s.Class.OrganizationId == organizationId
      );
    if (sm == null)
    {
      return false;
    }

    db.StudyMaterials.Remove(sm);
    return true;

  }

  public async Task SaveChangesInStudyMaterialTable()
  {
    await db.SaveChangesAsync();
  }
}