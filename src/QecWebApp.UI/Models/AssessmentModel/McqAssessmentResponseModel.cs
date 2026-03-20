namespace QecWebApp.UI.Models.AssessmentModel;

public class McqAssessmentResponseModel
{

    public int Id { get; set; }
    public int DurationMinutes { get; set; }
    public int TotalQuestions { get; set; }
    public string StartTimeUtc { get; set; } = string.Empty;
    public string EndTimeUtc { get; set; } = string.Empty;
    public IList<McqQuestion> McqQuestions { get; set; } = new List<McqQuestion>();
}

public class McqQuestion
{
    public int Id { get; set; }
    public string Text { get; set; } = string.Empty;
    public string OptionA { get; set; } = string.Empty;
    public string OptionB { get; set; } = string.Empty;
    public string OptionC { get; set; } = string.Empty;
    public string OptionD { get; set; } = string.Empty;
}