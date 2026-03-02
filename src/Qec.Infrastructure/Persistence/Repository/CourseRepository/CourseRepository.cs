using Microsoft.EntityFrameworkCore;
using Qec.Domain.Entities.cs;
using Qec.Domain.Repository.ICourseRepository;
using Qec.Infrastructure.Persistence.Data;

namespace Qec.Infrastructure.Persistence.Repository.CourseRepository;

public class CourseRepository(ApplicationDbContext db) : ICourseRepository
{
  public async Task<Course> AddCourse(Course course)
  {
    var c = await db.Courses.AddAsync(course);
    return c.Entity;
  }

  public async Task<bool> DeleteCourse(int organizationId, int courseId)
  {

    var course = await db.Courses.FirstOrDefaultAsync(c => c.Id == courseId && c.OrganizationId == organizationId);
    if (course == null)
    {
      return false;
    }
    db.Remove(course);
    return true;
  }

  public async Task<List<Course>> GetAllCoursesByCreatorId(int organizationId, int createdById)
  {
    return await db.Courses.Where(c =>
      c.CreatedBy == createdById && c.OrganizationId == organizationId).ToListAsync();
  }

  public async Task<Course?> GetCourseById(int organizationId, int courseId)
  {

    var course = await db.Courses.FirstOrDefaultAsync(c => c.Id == courseId && c.OrganizationId == organizationId);
    if (course == null)
    {
      return null;
    }

    return course;
  }

  public async Task SaveCourseInTable()
  {
    await db.SaveChangesAsync();
  }
}