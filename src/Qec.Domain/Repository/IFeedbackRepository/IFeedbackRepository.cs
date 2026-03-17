using Qec.Domain.Entities.cs;
using Qec.Domain.Enums.Feedback.FeedbackFor;

namespace Qec.Domain.Repository.IFeedbackRepository;

public interface IFeedbackRepository
{
    Task CreateFeedback(Feedback feedback);
    Task<Feedback?> GetFeedbackById(int organizationId, int feedbackId);
    Task<List<Feedback>> GetFeedbackByTarget(int organizationId, FeedbackFor target);
  
    Task SaveChangesInFeedbackTable();
}