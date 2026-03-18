using Qec.Domain.Entities.cs;

namespace Qec.Domain.Repository.IMcqAssessmentOnlineRepository;

public interface IMcqAssessmentOnlineRepository
{
    Task CreateOnlineMcqAssessment(McqAssessmentOnline mcqAssessmentOnline);
    Task SaveChangesInMcqTableTask();
}