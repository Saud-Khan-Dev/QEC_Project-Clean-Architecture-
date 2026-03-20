namespace Qec.Contract.Assessment.DTOs;

public record McqSubmissionRequest(
    int OrganizationId,
    int StudentId,
    int AssessmentId,
    int McqAssessmentOnlineId,
    IList<McqSubmissionAnswerRequest> McqSubmissionAnswerDto
);

public record McqSubmissionAnswerRequest(
    int McqQuestionId,
    string SelectedOption
);