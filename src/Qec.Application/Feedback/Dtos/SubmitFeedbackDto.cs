namespace Qec.Application.Feedback.Dtos;

public record SubmitFeedbackDto(
        int FeedbackId,
        int Rating,
        string Comment,
        IList<FeedbackAnswerDto> FeedbackAnswer
    );



