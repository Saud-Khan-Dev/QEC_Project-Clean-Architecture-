namespace Qec.Domain.Entities.cs;

public class FeedbackSubmission
{
    public FeedbackSubmission(
        int feedbackId,
        int submittedBy,
        int rating,
        string comment)
    {
        FeedbackId = feedbackId;
        SubmittedBy = submittedBy;
        Rating = rating;
        Comment = comment;
        SubmittedAt = DateTime.UtcNow;
    }

    private FeedbackSubmission()
    { }

    public int Id { get; set; }

    public int FeedbackId { get; private set; }
    public Feedback Feedback { get; set; } = null!;
    public int SubmittedBy { get; private set; }
    public int Rating { get; private set; }
    public string Comment { get; private set; }
    public DateTime SubmittedAt { get; private set; }

    public ICollection<FeedbackQuestionAnswers> FeedbackQuestionAnswers { get; set; } = new List<FeedbackQuestionAnswers>();

    public void AddAnswers(IList<FeedbackQuestionAnswers> submittedFeedbackAnswers)
    {
        foreach (var a in submittedFeedbackAnswers)
        {
            FeedbackQuestionAnswers.Add(a);
        }
    }

}