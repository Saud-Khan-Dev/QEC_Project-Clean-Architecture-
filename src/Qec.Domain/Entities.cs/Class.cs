namespace Qec.Domain.Entities.cs;

public class Class
{
  public Class(int organizationId, string className, int createdById)
  {
    OrganizationId = organizationId;
    ClassName = className;
    CreatedById = createdById;
    if (organizationId <= 0)
      throw new ArgumentException("Invalid organization id");

    if (createdById <= 0)
      throw new ArgumentException("Invalid creator id");

    if (string.IsNullOrWhiteSpace(className))
      throw new ArgumentException("Class name is required");
  }

  public int Id { get; set; }
  public int OrganizationId { get; set; }
  public int CreatedById { get; set; }
  public string ClassName { get; set; }
  public ICollection<StudentEnrollment> Enrollments { get; private set; } = new List<StudentEnrollment>();
  public ICollection<TeachingAssignment> TeachingAssignments { get; private set; } = new List<TeachingAssignment>();
  public ICollection<Assessment> Assessments { get; private set; } = new List<Assessment>();
  public ICollection<StudyMaterial> StudyMaterials { get; private set; } = new List<StudyMaterial>();

}