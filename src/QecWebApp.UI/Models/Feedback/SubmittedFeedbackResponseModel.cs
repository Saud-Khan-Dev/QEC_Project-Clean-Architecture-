namespace QecWebApp.UI.Models.Feedback;

public class SubmittedFeedbackResponseModel
{
    public int Id { get; set; }

    public int FeedbackId { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Target { get; set; } = string.Empty;

    public string Subject { get; set; } = string.Empty;

    public string Comment { get; set; } = string.Empty;

    public int Rating { get; set; }

    public string SubmittedAt { get; set; } = string.Empty;
}