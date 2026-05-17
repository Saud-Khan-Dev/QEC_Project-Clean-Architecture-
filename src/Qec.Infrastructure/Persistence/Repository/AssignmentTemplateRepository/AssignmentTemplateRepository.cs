using Microsoft.EntityFrameworkCore;
using Qec.Infrastructure.Persistence.Data;

public class AssignmentTemplateRepository(ApplicationDbContext db) : IAssignmentTemplateRepository
{
  public async Task<AssignmentTemplate?> GetAssignmentTemplate(int organizationId, int assessmentId)
  {
    return await db.AssignmentTemplates.FirstOrDefaultAsync(a => a.AssessmentId == assessmentId && a.Assessment.Class.OrganizationId == organizationId);
  }
}