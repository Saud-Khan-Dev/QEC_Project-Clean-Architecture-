using McqComplexityEnum = Qec.Application.Assessment.DTOs.McqComplexityEnum;

namespace QecWebApp.UI.Models.AssessmentModel;

public class CreateMcqsWithAiModel
{
    public int NumberOfQuestions { get; set; }
    public byte[] FileBuffer { get; set; } = Array.Empty<byte>();
    public McqComplexityEnum McqComplexityLevel { get; set; }
}