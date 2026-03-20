namespace Qec.Application.Assessment.DTOs;

public record McqAssessmentResponseDto(
    int Id,
    int DurationMinutes,
    int TotalQuestions,
    string StartTimeUtc,
    string EndTimeUtc,
    IList<McqQuestion> McqQuestions
);



public record McqQuestion(
    int Id,
    string Text,
    string OptionA,
    string OptionB,
    string OptionC,
    string OptionD
);