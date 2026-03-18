namespace Qec.Domain.Entities.cs;

public class McqAssessmentOnline
{
  public int Id { get; set; }
  public int OrganizationId { get; set; }
  public int AssessmentId { get; set; }
  public Assessment Assessment { get; set; } = null!;
  public int DurationMinutes { get; set; }
  public int TotalQuestions { get; set; }
  public DateTime StartTimeUtc { get; set; }
  public DateTime EndTimeUtc { get; set; }

  public ICollection<McqQuestion> McqQuestions{get; set; } = new List<McqQuestion>();

  public McqAssessmentOnline(int organizationId, int assessmentId, int durationMinutes, int totalQuestions, DateTime startTimeUtc, DateTime endTimeUtc)
  {
    OrganizationId = organizationId;
    AssessmentId = assessmentId;
    DurationMinutes = durationMinutes;
    TotalQuestions = totalQuestions;
    StartTimeUtc = startTimeUtc;
    EndTimeUtc = endTimeUtc;
  }

  public void AddMcqs(IList<McqQuestion> mcqQuestions)
  {
    foreach (var mcq in mcqQuestions)
    {
      McqQuestions.Add(mcq);
    }
  }
}