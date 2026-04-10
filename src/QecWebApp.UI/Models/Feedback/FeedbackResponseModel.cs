namespace QecWebApp.UI.Models.Feedback;

public class FeedbackResponseModel
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Target { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public IList<FeedbackQuestionResponse> FeedbackQuestions { get; set; } = new List<FeedbackQuestionResponse>();
    public int OrganizationId { get; set; }
    public string StartTime { get; set; } = string.Empty;
    public string EndTime { get; set; } = string.Empty;

}

public record FeedbackQuestionResponse(
int Id,
string Question
);
