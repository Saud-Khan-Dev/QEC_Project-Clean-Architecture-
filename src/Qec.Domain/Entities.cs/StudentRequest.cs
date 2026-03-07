namespace Qec.Domain.Entities.cs;

public class StudentRequest
{
    public int Id { get; set; }
    public int OrganizationId { get; set; }
    public string StudentName { get; set; }
    public int StudentId { get; set; }
    public int ClassId { get; set; }

    public StudentRequest(int classId, int organizationId, int studentId, string studentName)
    {
        if (classId <= 0 || organizationId <= 0 || studentId <= 0)
        {
            throw new ArgumentException("Invalid parameters");
        }
        ClassId = classId;
        OrganizationId = organizationId;
        StudentId = studentId;
        StudentName = studentName;
    }
}