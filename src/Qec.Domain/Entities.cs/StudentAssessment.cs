namespace Qec.Domain.Entities.cs;

public class StudentAssessment
{
  public StudentAssessment(int studentId, int assessmentId, double obtainedMarks)
  {
    AssessmentId = assessmentId;
    ObtainedMarks = obtainedMarks;
    StudentId = studentId;

  }

  private StudentAssessment() { }
  public int Id { get; set; }
  public int StudentId { get; set; }
  public Student Student { get; set; } = null!;
  public int AssessmentId { get; set; }
  public Assessment Assessment { get; set; } = null!;
  public double ObtainedMarks { get; set; }

}