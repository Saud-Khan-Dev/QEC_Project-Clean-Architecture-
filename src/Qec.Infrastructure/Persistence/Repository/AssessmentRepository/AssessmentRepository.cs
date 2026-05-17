using Microsoft.EntityFrameworkCore;
using Qec.Domain.Entities.cs;
using Qec.Domain.Repository.IAssessmentRepository;
using Qec.Infrastructure.Persistence.Data;

namespace Qec.Infrastructure.Persistence.Repository.AssessmentRepository;

public class AssessmentRepository(ApplicationDbContext db) : IAssessmentRepository
{
  public async Task<Assessment> CreateAssessment(Assessment assessment)
  {
    var assess = await db.Assessments.AddAsync(assessment);
    return assess.Entity;
  }

  public async Task<List<Assessment>> GetAllAssessmentsByClassId(int organizationId, int classId)
  {
    var now = DateTime.Now;
    return await db.Assessments.Include(a => a.Class)
      .Where(c => c.Class.Id == classId
       && c.Class.OrganizationId == organizationId
       ).ToListAsync();
  }

  public async Task<List<Assessment>> GetAllAssignmentsByClassId(int organizationId, int classId)
  {
    return await db.Assessments.Where(a => a.Class.OrganizationId == organizationId && a.ClassId == classId && a.Category == Domain.Enums.Assessment.Category.Assignment).ToListAsync();
  }

  public async Task<Assessment?> GetAssessmentsByClassId(int organizationId, int classId)
  {
    return await db.Assessments.Include(a => a.Class)
      .FirstOrDefaultAsync(a => a.Class.Id == classId && a.Class.OrganizationId == organizationId);
  }

  public async Task SaveChangesInAssessmentTable()
  {
    await db.SaveChangesAsync();
  }
}