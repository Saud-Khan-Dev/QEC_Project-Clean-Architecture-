namespace Qec.Application.Feedback.Dtos;

public record FeedbackResponse(
    int Id,
    string Title,
    string Target,
    string Subject,
    IList<FeedbackQuestionDtoResponse> FeedbackQuestions,
    int OrganizationId,
    string StartTime,
    string EndTime
    );


public record FeedbackQuestionDtoResponse(
int Id,
string Question
);