using Microsoft.EntityFrameworkCore;
using Qec.Domain.Entities.cs;
using Qec.Domain.Repository.IStudentEnrollmentInClass;
using Qec.Infrastructure.Persistence.Data;

namespace Qec.Infrastructure.Persistence.Repository.StudentEnrollmentInClassRepository;

public class StudentEnrollmentInClassRepository(ApplicationDbContext db) : IStudentEnrollmentInClass
{
  public async Task<StudentEnrollment> AddEnrollment(StudentEnrollment studentEnrollment)
  {
    var enrollment = await db.StudentEnrollments.AddAsync(studentEnrollment);
    return enrollment.Entity;
  }

  public async Task<List<StudentEnrollment>> GetEnrollment(int organizationId, int studentId)
  {
    return await db.StudentEnrollments.Where(s => s.OrganizationId == organizationId && s.StudentId == studentId)
      .Include(s => s.Class)
      .AsNoTracking()
      .ToListAsync();
  }
}