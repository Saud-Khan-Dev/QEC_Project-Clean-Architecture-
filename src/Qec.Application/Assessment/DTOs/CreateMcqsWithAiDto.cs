namespace Qec.Application.Assessment.DTOs;

public record CreateMcqsWithAiDto(
    int NumberOfQuestions,
    byte[] FileBuffer,
    McqComplexityEnum McqComplexityLevel
);
public enum McqComplexityEnum
{
    Easy,
    Medium,
    Hard
}