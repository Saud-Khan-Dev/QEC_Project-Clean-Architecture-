namespace Qec.Application.Feedback.Dtos;

public record SubmitFeedbackDto(
        int OrganizationId,
        int FeedbackId,
        int SubjectId,
        int SubmittedBy,
        int Rating,
        string Comment
    );