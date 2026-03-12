using Qec.Domain.Entities.cs;

namespace Qec.Domain.Repository.IStudentAssessmentRepository;

public interface IStudentAssessmentRepository
{
    Task UploadStudentMarks(IList<StudentAssessment> studentAssessment);

    Task SaveChangesInStudentAssessmentTable();
}