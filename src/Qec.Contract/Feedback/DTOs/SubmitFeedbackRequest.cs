namespace Qec.Contract.Feedback.DTOs;

public record SubmitFeedbackRequest(
    int OrganizationId,
    int FeedbackId,
    int SubjectId,
    int SubmittedBy,
    int Rating,
    string Comment
);