namespace Qec.Application.Assessment.DTOs;

public record CreateOnlineAssessmentDto
(
    int OrganizationId,
    CreateAssessmentDto CreateAssessment,
    List<McqDto> Mcqs,
    int DurationMinutes,
    int TotalQuestions,
    DateTime StartTimeUtc,
    DateTime EndTimeUtc
);