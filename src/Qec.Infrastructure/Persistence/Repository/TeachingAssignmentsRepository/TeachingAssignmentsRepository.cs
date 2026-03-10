using Microsoft.EntityFrameworkCore;
using Qec.Domain.Entities.cs;
using Qec.Domain.Repository.ITeachingAssignmentsRepository;
using Qec.Infrastructure.Persistence.Data;

namespace Qec.Infrastructure.Persistence.Repository.TeachingAssignmentsRepository;

public class TeachingAssignmentsRepository(ApplicationDbContext db) : ITeachingAssignmentsRepository
{
  public async Task<TeachingAssignment?> AddTheAssignment(TeachingAssignment teachingAssignment)
  {
    var teachingAssignments = await db.TeachingAssignments.FirstOrDefaultAsync(a =>
      a.OrganizationId == teachingAssignment.OrganizationId && a.ClassId == teachingAssignment.ClassId &&
      a.FacultyId == teachingAssignment.FacultyId);
    if (teachingAssignments != null)
    {
      return null;
    }
    var ta = await db.TeachingAssignments.AddAsync(teachingAssignment);
    return ta.Entity;
  }

  public async Task<TeachingAssignment?> GetCourseByClassId(int organizationId, int classId)
  {
    return await db.TeachingAssignments.Include(t => t.Course).FirstOrDefaultAsync(
      t => t.ClassId == classId && t.OrganizationId == organizationId
      );
  }

  public async Task<List<TeachingAssignment>> GetAllTeacherAssignments(int organizationId, int facultyId)
  {
    return await db.TeachingAssignments.Where(t => t.OrganizationId == organizationId && t.FacultyId == facultyId).Include(t => t.Class).Include(t => t.Course)
      .ToListAsync();
  }

  public async Task<bool> RemoveTheAssignment(int organizationId, int assignmentId)
  {
    var teachingAssignments = await db.TeachingAssignments.FirstOrDefaultAsync(a =>
      a.OrganizationId == organizationId && a.Id == assignmentId);
    if (teachingAssignments == null)
    {
      return false;
    }

    db.TeachingAssignments.Remove(teachingAssignments);
    return true;

  }

  public async Task SaveChangesInTeachingAssignmentTable()
  {
    await db.SaveChangesAsync();
  }
}