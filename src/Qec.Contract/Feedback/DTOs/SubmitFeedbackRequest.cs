namespace Qec.Contract.Feedback.DTOs;

public record SubmitFeedbackRequest(
    int FeedbackId,
    int Rating,
    string Comment,
    IList<FeedbackAnswerRequest> FeedbackAnswer
);

public record FeedbackAnswerRequest(
int FeedbackQuestionId,
string Answer
);