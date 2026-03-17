using Microsoft.EntityFrameworkCore;
using Qec.Domain.Entities.cs;
using Qec.Domain.Enums.Feedback.FeedbackAbout;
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
  public async Task<List<FeedbackSubmission>> GetSubmittedFeedback(
     int organizationId,
     string? sortByRating,
     string? category,
     string? sortBydate)
  {
    IQueryable<FeedbackSubmission> feedbackQuery = db.FeedbackSubmissions;

    // Filter by organization FIRST
    feedbackQuery = feedbackQuery
        .Where(f => f.Feedback.OrganizationId == organizationId).Include(f => f.Feedback);

    // Category filter (enum-safe)
    if (!string.IsNullOrEmpty(category) &&
        Enum.TryParse<FeedbackAbout>(category, true, out var parsedCategory))
    {
      feedbackQuery = feedbackQuery
          .Where(f => f.Feedback.Subject == parsedCategory);
    }

    // Sorting
    if (sortByRating == "des")
      feedbackQuery = feedbackQuery.OrderByDescending(f => f.Rating);
    else if (sortByRating == "asc")
      feedbackQuery = feedbackQuery.OrderBy(f => f.Rating);

    if (sortBydate == "recent")
      feedbackQuery = feedbackQuery.OrderByDescending(f => f.SubmittedAt);

    return await feedbackQuery.ToListAsync();
  }
}