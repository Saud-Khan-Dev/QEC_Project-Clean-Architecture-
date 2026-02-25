namespace Qec.Domain.Entities.cs;

public class TeachingAssignment
{
  public TeachingAssignment(int organizationId, int facultyId, int courseId, int classId)
  {
    OrganizationId = organizationId;
    FacultyId = facultyId;
    CourseId = courseId;
    ClassId = classId;
  }

  public int Id { get; set; }

  public int OrganizationId { get; set; }
  public int FacultyId { get; set; }
  public Faculty Faculty { get; set; } = null!;

  public int CourseId { get; set; }
  public Course Course { get; set; } = null!;

  public int ClassId { get; set; }
  public Class Class { get; set; } = null!;

}

