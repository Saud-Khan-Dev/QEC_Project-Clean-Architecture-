namespace Qec.Contract.Feedback.DTOs;

public record CreateFeedbackRequest(
    string Title,
    string Message,
    string Target,
    string Subject,
    int CreatedBy,
    int OrganizationId,
    DateTime StartTime,
    DateTime EndTime
);


