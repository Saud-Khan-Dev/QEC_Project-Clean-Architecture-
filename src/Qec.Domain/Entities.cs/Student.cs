namespace Qec.Domain.Entities.cs;

public class Student
{

  public int Id { get; set; }
  public int UserId { get; set; }
  public User User { get; set; } = null!;
  public bool IsEnrollmentRequestAccepted { get; set; }
  public bool IsEnrollmentInPending { get; set; }

  public ICollection<StudentEnrollment> Enrollments { get; private set; } = new List<StudentEnrollment>();
  public Student(int userId, bool isEnrollmentRequestAccepted, bool isEnrollmentInPending)
  {
    UserId = userId;
    IsEnrollmentRequestAccepted = isEnrollmentRequestAccepted;
    IsEnrollmentInPending = isEnrollmentInPending;
  }



}