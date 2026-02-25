using Qec.Domain.Entities.cs;

namespace Qec.Domain.Repository.ICourseRepository;

public interface ICourseRepository
{
  Task<Course> AddCourse(Course course);
  Task<Course?> GetCourseById(int organizationId, int courseId);
  Task<Course?> UpdateCourse(int organizationId, int courseId, Course course);
  Task<int?> DeleteCourse(int organizationId, int courseId);

}