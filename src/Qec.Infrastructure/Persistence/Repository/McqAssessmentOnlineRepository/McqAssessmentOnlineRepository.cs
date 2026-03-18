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

  public async Task SaveChangesInMcqTableTask()
  {
    await db.SaveChangesAsync();
  }
}