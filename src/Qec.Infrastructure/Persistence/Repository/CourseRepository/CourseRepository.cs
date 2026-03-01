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

  public async Task<bool> DeleteCourse(int courseId)
  {

    var course = await db.Courses.FindAsync(courseId);
    if (course == null)
    {
      return false;
    }
    db.Remove(course);
    return true;
  }

  public async Task<Course?> GetCourseById(int courseId)
  {
    
    var course = await db.Courses.FindAsync(courseId);
    if (course == null)
    {
      return null;
    }

    return course;
  }

  public async Task<Course?> UpdateCourse(int courseId, Course course)
  {
    var c = await db.Courses.FindAsync(courseId);
    if (c == null)
    {
      return null;
    }
    c.CourseTitle = course.CourseTitle;
    c.Description = course.Description;
    c.LectureHours = course.LectureHours;
    c.LabHours = course.LabHours;
    c.IsActive = course.IsActive;
    c.IsElective = course.IsElective;
    return c;
  }

  public async Task SaveCourseInTable()
  {
    await db.SaveChangesAsync();
  }
}