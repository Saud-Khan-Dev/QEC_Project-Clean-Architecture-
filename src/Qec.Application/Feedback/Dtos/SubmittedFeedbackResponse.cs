namespace Qec.Application.Feedback.Dtos;

public  record SubmittedFeedbackResponse(
    int Id,
    int FeedackId,
    string Title,
    string Target,
    string Subject,
    string Comment,
    int Rating,
    string SubmittedAt
    );