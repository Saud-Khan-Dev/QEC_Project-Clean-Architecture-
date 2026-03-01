using Qec.Domain.Entities.cs;

namespace Qec.Domain.Repository.ICourseRepository;

public interface ICourseRepository
{
  Task<Course> AddCourse(Course course);
  Task<Course?> GetCourseById(int courseId);
  Task<Course?> UpdateCourse(int courseId, Course course);
  Task<bool> DeleteCourse(int courseId);
  Task SaveCourseInTable();

}