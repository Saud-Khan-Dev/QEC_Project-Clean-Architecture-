namespace Qec.Contract.Feedback.DTOs;

public record CreateFeedbackRequest(
    string Title,
    string Message,
    string Target,
    string Subject,
    int CreatedBy,
    int OrganizationId,
    IList<FeedbackQuestionRequest> FeedbackQuestions,
    DateTime StartTime,
    DateTime EndTime
);

public record FeedbackQuestionRequest(
string Question
);

