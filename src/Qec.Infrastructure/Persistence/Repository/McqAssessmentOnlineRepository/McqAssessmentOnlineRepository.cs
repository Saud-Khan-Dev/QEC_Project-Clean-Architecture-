using Microsoft.EntityFrameworkCore;
using Qec.Domain.Entities.cs;
using Qec.Domain.Repository.IMcqAssessmentOnlineRepository;
using Qec.Infrastructure.Persistence.Data;

namespace Qec.Infrastructure.Persistence.Repository.McqAssessmentOnlineRepository;

public class McqAssessmentOnlineRepository
  (ApplicationDbContext db) : IMcqAssessmentOnlineRepository
{
  public async Task<McqAssessmentOnline> CreateOnlineMcqAssessment(McqAssessmentOnline mcqAssessmentOnline)
  {
    var mcqAssessment = await db.McqAssessmentOnlines.AddAsync(mcqAssessmentOnline);
    return mcqAssessment.Entity;
  }

  public async Task<McqAssessmentOnline?> GetMcqAssessment(int organizationId, int assessmentId)
  {
    return await db.McqAssessmentOnlines
      .Include(m=>m.McqQuestions)
      .FirstOrDefaultAsync(m => m.OrganizationId == organizationId && m.AssessmentId == assessmentId);
  }

  public async Task SaveChangesInMcqTableTask()
  {
    await db.SaveChangesAsync();
  }
}