namespace Qec.Application.Feedback.Dtos;

public record FeedbackResponse(
    int Id,
    string Title,
    string Target,
    int OrganizationId,
    string StartTime,
    string EndTime
    );