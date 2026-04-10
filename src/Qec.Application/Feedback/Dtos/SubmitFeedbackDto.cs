namespace Qec.Application.Feedback.Dtos;

public record SubmitFeedbackDto(
        int OrganizationId,
        int FeedbackId,
        int SubmittedBy,
        int Rating,
        string Comment,
        IList<FeedbackAnswerDto> FeedbackAnswer
    );



