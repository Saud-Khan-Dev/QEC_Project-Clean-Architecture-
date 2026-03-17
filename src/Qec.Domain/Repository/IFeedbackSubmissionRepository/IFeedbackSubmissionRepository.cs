using Qec.Domain.Entities.cs;

namespace Qec.Domain.Repository.IFeedbackSubmissionRepository;

public interface IFeedbackSubmissionRepository
{
    Task SubmitFeedback(FeedbackSubmission feedbackSubmission);
    Task<bool> IsSubmitFeedback(int organizationId, int feedbackId);
    Task<List<FeedbackSubmission>> GetSubmittedFeedback(int organizationId, string? sortByRating, string? category, string? sortBydate);
    Task SaveChangesInFeebacksubmissionTable();
}