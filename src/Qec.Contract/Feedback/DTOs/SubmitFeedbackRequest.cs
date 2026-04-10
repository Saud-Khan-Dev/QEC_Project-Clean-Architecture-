namespace Qec.Contract.Feedback.DTOs;

public record SubmitFeedbackRequest(
    int OrganizationId,
    int FeedbackId,
    int SubmittedBy,
    int Rating,
    string Comment,
    IList<FeedbackAnswerRequest> FeedbackAnswer
);

public record FeedbackAnswerRequest(
int Id,
string Answer
);