namespace Qec.Contract.Document.DTOs;

public record SubmitReviewRequest(
    int Id,
    int OrganizationId,
    int DocumentTemplateId,
    int SubmittedById,
    bool IsApproved,
    string Comment
);