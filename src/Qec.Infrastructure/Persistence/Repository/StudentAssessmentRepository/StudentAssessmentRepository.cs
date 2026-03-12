using Qec.Domain.Entities.cs;
using Qec.Domain.Repository.IStudentAssessmentRepository;
using Qec.Infrastructure.Persistence.Data;

namespace Qec.Infrastructure.Persistence.Repository.StudentAssessmentRepository;

public class StudentAssessmentRepository(ApplicationDbContext db) : IStudentAssessmentRepository
{
  public async Task UploadStudentMarks(IList<StudentAssessment> studentAssessment)
  {
    await db.StudentAssessments.AddRangeAsync(studentAssessment);
  }
  public async Task SaveChangesInStudentAssessmentTable()
  {
    await db.SaveChangesAsync();
  }

}