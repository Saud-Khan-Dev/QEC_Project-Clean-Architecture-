namespace Qec.Application.Assessment.DTOs;

public record McqSubmissionDto(
    int OrganizationId,
    int StudentId,
    int AssessmentId,
    int McqAssessmentOnlineId,
    IList<McqSubmissionAnswerDto> McqSubmissionAnswerDto
    );


public record McqSubmissionAnswerDto(
    int McqQuestionId,
    string SelectedOption
    );