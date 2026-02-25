namespace Qec.Domain.Entities.cs;

public class Class
{
  public Class(int organizationId, string className, int createdById)
  {
    OrganizationId = organizationId;
    ClassName = className;
    CreatedById = createdById;
  }

  public int Id { get; set; }
  public int OrganizationId { get; set; }
  public int CreatedById { get; set; }
  public string ClassName { get; set; }
  public ICollection<StudentEnrollment> Enrollments { get; private set; } = new List<StudentEnrollment>();
  public ICollection<TeachingAssignment> TeachingAssignments { get; private set; } = new List<TeachingAssignment>();
}