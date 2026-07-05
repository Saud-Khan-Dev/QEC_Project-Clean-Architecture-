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
    var time = DateTime.Now;
    Console.WriteLine($"Checking Assessment: {assessmentId} for Org: {organizationId} at Time: {time}");
    return await db.McqAssessmentOnlines
        .Include(m => m.McqQuestions)
        .FirstOrDefaultAsync(m =>
            m.OrganizationId == organizationId &&
            m.AssessmentId == assessmentId &&
            m.StartTimeUtc <= time &&
            m.EndTimeUtc >= time
        );
  }

  public async Task SaveChangesInMcqTableTask()
  {
    await db.SaveChangesAsync();
  }
}