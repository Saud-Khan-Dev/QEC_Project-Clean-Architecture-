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
        int organizationId
    )
    {
        Title = title;
        Message = message;
        Target = target;
        Subject = subject;
        CreatedBy = createdBy;
        OrganizationId = organizationId;
        CreatedAt = DateTime.UtcNow;
    }

    private Feedback() { }
    public int Id { get; set; }
    public string Title { get; private set; }
    public string Message { get; private set; }
    public FeedbackFor Target { get; private set; }
    public FeedbackAbout Subject { get; private set; }
    public int CreatedBy { get; private set; }
    public int OrganizationId { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public bool IsActive { get; set; } = true;
    public ICollection<FeedbackSubmission> FeedbackSubmissions = new List<FeedbackSubmission>();
    public void Deactivate()
    {
        IsActive = false;
    }
}