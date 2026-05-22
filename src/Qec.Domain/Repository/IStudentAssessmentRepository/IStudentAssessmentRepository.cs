using Qec.Domain.Entities.cs;

namespace Qec.Domain.Repository.IStudentAssessmentRepository;

public interface IStudentAssessmentRepository
{
    Task UploadStudentMarks(IList<StudentAssessment> studentAssessment);
    Task AddStudentAssessment(StudentAssessment studentAssessment);
    Task<bool> IsStudentAssessmentExist(int assessmentId, int studentId);
    Task UpdateMarks(int assessmentId, int studentId, double obtainedMarks);
    Task<List<StudentAssessment>> GetStudentMarks(int organizationId, int studentId, int classId);
    Task SaveChangesInStudentAssessmentTable();
}