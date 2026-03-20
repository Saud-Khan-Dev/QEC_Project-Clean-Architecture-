using Qec.Domain.Entities.cs;

namespace Qec.Domain.Repository.IMcqSubmissionRepository;

public interface IMcqSubmissionRepository
{
    Task<bool>  SubmitMcqs(McqSubmission mcqSubmission);
    Task<McqSubmission?> GetSubmittedMcq(int studentId, int mcqAssessmentOnlineId); 
    Task SaveChangesInMcqSubmissionTable();
}