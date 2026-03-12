namespace Qec.Domain.Entities.cs;

public class Admin
{
  public int Id { get; set; }
  public int UserId { get; set; }
  public string EmployeeId { get; private set; } = null!;
  public string Qualification { get; private set; } = null!;

  public User User { get; private set; } = null!;

  private Admin() { }

  public Admin(int userId, string employeeId, string qualification)
  {
    if (string.IsNullOrWhiteSpace(employeeId))
      throw new ArgumentException("Employee ID is required.");
    UserId = userId;
    EmployeeId = employeeId;
    Qualification = qualification;
  }
}