namespace Qec.Application.Document.DTOs;

public record SubmitReviewDto(
    int Id,
    int OrganizationId,
    int DocumentTemplateId,
    int SubmittedById,
    bool IsApproved,
    string Comment
    );