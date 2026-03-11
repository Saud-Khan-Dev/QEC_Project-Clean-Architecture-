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

  public async Task<List<StudentEnrollment>> GetEnrolledStudentsInClass(int organizationId, int classId)
  {
    return await db.StudentEnrollments
      .Include(e => e.Student)
      .ThenInclude(e => e.User)
      .Where(e => e.OrganizationId == organizationId && e.ClassId == classId)
      .AsNoTracking()
      .ToListAsync();
  }

  public async Task<List<StudentEnrollment>> GetEnrollment(int organizationId, int studentId)
  {
    return await db.StudentEnrollments.Where(s => s.OrganizationId == organizationId && s.StudentId == studentId)
      .Include(s => s.Class)
      .AsNoTracking()
      .ToListAsync();
  }
}