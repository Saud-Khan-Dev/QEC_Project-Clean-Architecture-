using Qec.Domain.Entities.cs;

namespace Qec.Domain.Repository.IAssessmentRepository;

public interface IAssessmentRepository
{
    Task<Assessment?> CreateAssessment(Assessment assessment);

}