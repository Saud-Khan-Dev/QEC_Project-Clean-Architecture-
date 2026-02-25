namespace Qec.Domain.Entities.cs;

public class StudentEnrollment
{
  private StudentEnrollment() { }

  public int Id { get; set; }

  public int OrganizationId { get; private set; }

  public int StudentId { get; private set; }
  public Student Student { get; private set; } = null!;

  public int ClassId { get; private set; }
  public Class Class { get; private set; } = null!;

  public DateTime EnrolledAt { get; private set; }
  public bool IsActive { get; private set; }


  public static StudentEnrollment Enroll(int organizationId,
        int studentId,
        int classId)
  {
    return new StudentEnrollment
    {
      OrganizationId = organizationId,
      StudentId = studentId,
      ClassId = classId,
      IsActive = true,
      EnrolledAt = DateTime.UtcNow
    };
  }

}