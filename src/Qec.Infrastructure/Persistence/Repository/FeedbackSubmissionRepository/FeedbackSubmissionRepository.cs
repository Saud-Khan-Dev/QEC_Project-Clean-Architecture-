using Microsoft.EntityFrameworkCore;
using Qec.Domain.Entities.cs;
using Qec.Domain.Repository.IFeedbackSubmissionRepository;
using Qec.Infrastructure.Persistence.Data;

namespace Qec.Infrastructure.Persistence.Repository.FeedbackSubmissionRepository;

public class FeedbackSubmissionRepository(ApplicationDbContext db) : IFeedbackSubmissionRepository
{

  public async Task SubmitFeedback(FeedbackSubmission feedbackSubmission)
  {
    await db.FeedbackSubmissions.AddAsync(feedbackSubmission);
  }
  public async Task SaveChangesInFeebacksubmissionTable()
  {
    await db.SaveChangesAsync();
  }

  public async Task<bool> IsSubmitFeedback(int organizationId, int feedbackId)
  {
    var isSubmitted = await db.FeedbackSubmissions.FirstOrDefaultAsync(s =>
      s.Feedback.Id == feedbackId && s.Feedback.OrganizationId == organizationId);
    if (isSubmitted != null)
    {
      return true;
    }

    return false;
  }
}