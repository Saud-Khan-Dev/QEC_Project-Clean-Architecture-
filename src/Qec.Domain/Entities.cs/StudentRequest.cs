namespace Qec.Domain.Entities.cs;

public class StudentRequest
{
  public int Id { get; set; }
  public int OrganizationId { get; set; }
  public int StudentId { get; set; }
  public User? User { get; set; }
  public int ClassId { get; set; }

  public StudentRequest(int classId, int organizationId, int studentId)
  {
    ClassId = classId;
    OrganizationId = organizationId;
    StudentId = studentId;
  }


}