using Microsoft.EntityFrameworkCore;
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

  public async Task UpdateMarks(int assessmentId, int studentId, int obtainedMarks)
  {
    var existing = await db.StudentAssessments.FirstOrDefaultAsync(s =>
      s.AssessmentId == assessmentId && s.StudentId == studentId);
    if (existing != null)
    {
      existing.ObtainedMarks = obtainedMarks;
      db.StudentAssessments.Update(existing);
    }
  }

  public async Task<bool> IsStudentAssessmentExist(int assessmentId, int studentId)
  {
    var existing = await db.StudentAssessments.FirstOrDefaultAsync(s =>
      s.AssessmentId == assessmentId && s.StudentId == studentId);
    if (existing == null)
    {
      return true;
    }

    return false;
  }

  public async Task<List<StudentAssessment>> GetStudentMarks(int organizationId, int studentId, int classId)
  {

    var res = await db.StudentAssessments
        .Where(s =>
            s.StudentId == studentId &&
            s.Assessment.ClassId == classId &&
            s.Assessment.Class.OrganizationId == organizationId)
        .Include(s => s.Assessment)
        .ToListAsync();

    return res;

  }

  public async Task AddStudentAssessment(StudentAssessment studentAssessment)
  {
    await db.StudentAssessments.AddAsync(studentAssessment);
  }
}