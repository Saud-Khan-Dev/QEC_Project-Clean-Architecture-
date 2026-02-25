namespace Qec.Domain.Entities.cs;

public class Course

{
  public Course(int organizationId, string courseTitle, string description, int lectureHours, int labHours, bool isElective, bool isActive)
  {
    OrganizationId = organizationId;
    CourseTitle = courseTitle;
    Description = description;
    LectureHours = lectureHours;
    LabHours = labHours;
    IsElective = isElective;
    IsActive = isActive;
  }

  public int Id { get; set; }
  public int OrganizationId { get; set; }
  public string CourseTitle { get; set; }
  public string Description { get; set; }
  public int LectureHours { get; set; }
  public int LabHours { get; set; }
  public bool IsElective { get; set; }
  public bool IsActive { get; set; }

  public ICollection<TeachingAssignment> TeachingAssignments { get; private set; } = new List<TeachingAssignment>();
}