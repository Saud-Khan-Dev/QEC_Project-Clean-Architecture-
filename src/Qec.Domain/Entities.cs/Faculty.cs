namespace Qec.Domain.Entities.cs;

public class Faculty
{
  public int Id { get; set; }
  public int UserId { get; set; }
  public string EmployeeId { get; private set; } = null!;
  public string Qualification { get; private set; } = null!;
  public ICollection<TeachingAssignment> TeachingAssignments { get; private set; } = new List<TeachingAssignment>();
  public ICollection<Assessment> Assessments { get; private set; } = new List<Assessment>();
  public User User { get; set; } = null!;
  private Faculty() { }
  public Faculty(int userId, string employeeId, string qualification)
  {
    if (string.IsNullOrWhiteSpace(employeeId))
      throw new ArgumentException("Employee ID is required.");

    UserId = userId;
    EmployeeId = employeeId;
    Qualification = qualification;

  }
}