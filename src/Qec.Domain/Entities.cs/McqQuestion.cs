using Qec.Domain.Enums.Assessment;

namespace Qec.Domain.Entities.cs;

public class McqQuestion
{
    public McqQuestion(
        string text,
        string optionA,
        string optionB,
        string optionC,
        string optionD,
        OptionType correctOption
        )
    {
        OptionA = optionA;
        OptionB = optionB;
        OptionC = optionC;
        OptionD = optionD;
        CorrectOption = correctOption;
        Text = text;
    }

    private McqQuestion() { }

    public int Id { get; set; }
    public int McqAssessmentOnlineId { get; set; }
    public McqAssessmentOnline McqAssessment { get; set; } = null!;
    public string Text { get; set; }
    public string OptionA { get; set; }
    public string OptionB { get; set; }
    public string OptionC { get; set; }
    public string OptionD { get; set; }
    public OptionType CorrectOption { get; set; }
}