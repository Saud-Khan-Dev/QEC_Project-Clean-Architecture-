namespace Qec.Domain.Entities.cs;

public class McqSubmissionAnswer
{
    public McqSubmissionAnswer(int mcqQuestionId, string selectedOption, bool isCorrect)
    {
        McqQuestionId = mcqQuestionId;
        SelectedOption = selectedOption;
        IsCorrect = isCorrect;
    }
    private McqSubmissionAnswer() { }
    public int Id { get; set; }
    public int McqSubmissionId { get; set; }
    public McqSubmission McqSubmission { get; set; } = null!;
    public int McqQuestionId { get; set; }
    public string SelectedOption { get; set; }
    public bool IsCorrect { get; set; }
}