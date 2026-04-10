using Qec.Domain.Enums.Feedback.FeedbackAbout;
using Qec.Domain.Enums.Feedback.FeedbackFor;

namespace Qec.Domain.Entities.cs;

public class Feedback
{
    public Feedback(
        string title,
        string message,
        FeedbackFor target,
        FeedbackAbout subject,
        int createdBy,
        int organizationId,
        DateTime startTime,
        DateTime endTime

    )
    {
        Title = title;
        Message = message;
        Target = target;
        Subject = subject;
        CreatedBy = createdBy;
        OrganizationId = organizationId;
        StartTime = startTime;
        EndTime = endTime;
    }

    private Feedback() { }
    public int Id { get; set; }
    public string Title { get; private set; }
    public string Message { get; private set; }
    public FeedbackFor Target { get; private set; }
    public FeedbackAbout Subject { get; private set; }
    public int CreatedBy { get; private set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public int OrganizationId { get; private set; }
    public ICollection<FeedbackSubmission> FeedbackSubmissions { get; set; } = new List<FeedbackSubmission>();
    public ICollection<FeedbackQuestions> FeedbackQuestions { get; private set; } = new List<FeedbackQuestions>();


    public void AddQuestions(IList<FeedbackQuestions> questions)
    {
        foreach (var q in questions)
        {
            FeedbackQuestions.Add(q);
        }
    }

}