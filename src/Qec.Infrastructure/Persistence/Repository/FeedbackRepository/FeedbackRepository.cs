using Microsoft.EntityFrameworkCore;
using Qec.Domain.Entities.cs;
using Qec.Domain.Enums.Feedback.FeedbackFor;
using Qec.Domain.Repository.IFeedbackRepository;
using Qec.Infrastructure.Persistence.Data;

namespace Qec.Infrastructure.Persistence.Repository.FeedbackRepository;

public class FeedbackRepository(ApplicationDbContext db) : IFeedbackRepository
{
  public async Task CreateFeedback(Feedback feedback)
  {
    await db.Feedbacks.AddAsync(feedback);

  }

  public async Task<Feedback?> GetFeedbackById(int organizationId, int feedbackId)
  {
    return await db.Feedbacks.FirstOrDefaultAsync(f => f.Id == feedbackId && f.OrganizationId == organizationId);
  }

  public async Task<List<Feedback>> GetFeedbackByTarget(int organizationId, FeedbackFor target)
  {
    var now = DateTime.Now; // use UTC if your DB stores UTC
    return await db.Feedbacks
        .Where(f => f.OrganizationId == organizationId
                    && f.Target == target
                    && f.StartTime <= now
                    && f.EndTime >= now
                    ).Include(q=>q.FeedbackQuestions)
        .ToListAsync();
  }


  public async Task SaveChangesInFeedbackTable()
  {
    await db.SaveChangesAsync();
  }
}