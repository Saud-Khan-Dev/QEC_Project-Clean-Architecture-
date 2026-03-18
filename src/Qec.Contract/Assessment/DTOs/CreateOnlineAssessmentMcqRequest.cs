namespace Qec.Contract.Assessment.DTOs;

public record CreateOnlineAssessmentMcqRequest(
     int OrganizationId,
    CreateAssessmentRequest CreateAssessment,
    List<McqRequest> Mcqs,
    int DurationMinutes,
    int TotalQuestions,
    DateTime StartTimeUtc,
    DateTime EndTimeUtc
    );