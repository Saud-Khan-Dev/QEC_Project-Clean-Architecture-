namespace Qec.Domain.Entities.cs;

public class Student
{
  public int Id { get; set; }
  public int UserId { get; set; }
  public string RegistrationNumber { get; set; } = null!;
  public User User { get; set; } = null!;

  private Student() { }

  public Student(int userId, string registrationNumber)
  {
    if (string.IsNullOrWhiteSpace(registrationNumber))
      throw new ArgumentException("Employee ID is required.");

    UserId = userId;
    RegistrationNumber = registrationNumber;
  }
}