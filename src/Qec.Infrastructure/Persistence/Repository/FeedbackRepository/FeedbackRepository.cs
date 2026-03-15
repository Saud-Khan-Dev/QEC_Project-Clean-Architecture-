using Microsoft.EntityFrameworkCore;
using Qec.Domain.Entities.cs;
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

  public async Task SaveChangesInFeedbackTable()
  {
    await db.SaveChangesAsync();
  }
}