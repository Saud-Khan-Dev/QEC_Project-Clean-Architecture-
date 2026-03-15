namespace Qec.Domain.Entities.cs;

public class FeedbackSubmission
{
    public FeedbackSubmission(
        int feedbackId,
        int subjectId,
        int submittedBy,
        int rating,
        string comment)
    {
        FeedbackId = feedbackId;
        SubjectId = subjectId;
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
    public int SubjectId { get; private set; }
    public int SubmittedBy { get; private set; }
    public int Rating { get; private set; }
    public string Comment { get; private set; }
    public DateTime SubmittedAt { get; private set; }
}