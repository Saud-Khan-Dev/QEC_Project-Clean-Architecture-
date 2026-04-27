using Microsoft.EntityFrameworkCore;
using Qec.Domain.Entities.cs;
using Qec.Domain.Repository.IMcqSubmissionRepository;
using Qec.Infrastructure.Persistence.Data;

namespace Qec.Infrastructure.Persistence.Repository.McqSubmissionRepository;

public class McqSubmissionRepository(ApplicationDbContext db) : IMcqSubmissionRepository
{
  public async Task<bool> SubmitMcqs(McqSubmission mcqSubmission)
  {
    var isSubmitted = await db.McqSubmissions.FirstOrDefaultAsync(s => s.StudentId == mcqSubmission.StudentId && s.McqAssessmentOnlineId == mcqSubmission.McqAssessmentOnlineId);
    if (isSubmitted != null)
    {
      return true;
    }
    await db.McqSubmissions.AddAsync(mcqSubmission);
    return false;
  }
  public async Task SaveChangesInMcqSubmissionTable()
  {
    await db.SaveChangesAsync();
  }

  public async Task<McqSubmission?> GetSubmittedMcq(int studentId, int mcqAssessmentOnlineId)
  {
    return await db.McqSubmissions.FirstOrDefaultAsync();
  }
}