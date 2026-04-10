using Qec.Domain.Entities.cs;

public class FeedbackQuestionAnswers
{
  public FeedbackQuestionAnswers(string answer)
  {
    Answer = answer;
  }

  public int Id { get; set; }
  public string Answer { get; private set; }
  public int FeedbackQuestionId { get; set; }
  public int FeedbackSubmissionId { get; set; }
  public FeedbackSubmission FeedbackSubmission { get; set; } = null!;
}