using Qec.Domain.Entities.cs;

public class FeedbackQuestions
{
  public FeedbackQuestions(string question)
  {
    Question = question;
  }

  public int Id { get; set; }
  public string Question { get; private set; }
  public int FeedbackId { get; set; }
  public Feedback Feedback { get; set; } = null!;
}