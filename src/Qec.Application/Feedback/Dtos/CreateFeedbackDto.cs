using Qec.Domain.Enums.Feedback.FeedbackAbout;
using Qec.Domain.Enums.Feedback.FeedbackFor;

namespace Qec.Application.Feedback.Dtos;

public record CreateFeedbackDto(
        string Title,
        string Message,
        FeedbackFor Target,
        FeedbackAbout Subject,
        int CreatedBy,
        DateTime StartTime,
        DateTime EndTime,
        int OrganizationId,
        IList<FeedbackQuestionDto> FeedbackQuestions
);