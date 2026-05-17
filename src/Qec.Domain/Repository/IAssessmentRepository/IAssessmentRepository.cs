using Qec.Domain.Entities.cs;

namespace Qec.Domain.Repository.IAssessmentRepository;

public interface IAssessmentRepository
{
    Task<Assessment> CreateAssessment(Assessment assessment);
    Task<List<Assessment>> GetAllAssessmentsByClassId(int organizationId, int classId);
    Task<List<Assessment>> GetAllAssignmentsByClassId(int organizationId, int classId);
    Task<Assessment?> GetAssessmentsByClassId(int organizationId, int classId);
    Task SaveChangesInAssessmentTable();

}