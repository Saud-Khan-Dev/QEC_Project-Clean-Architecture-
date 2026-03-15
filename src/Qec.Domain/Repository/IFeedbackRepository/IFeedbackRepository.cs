using Qec.Domain.Entities.cs;

namespace Qec.Domain.Repository.IFeedbackRepository;

public interface IFeedbackRepository
{
    Task CreateFeedback(Feedback feedback);
    Task<Feedback?> GetFeedbackById(int organizationId, int feedbackId);
    Task SaveChangesInFeedbackTable();
}