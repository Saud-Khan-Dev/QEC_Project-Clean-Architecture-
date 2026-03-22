namespace Qec.Contract.Document.DTOs;

public record CreateDocumentTemplateRequest(
    int OrganizationId,
    string DocumentTitle,
    string Description,
    IList<DocumentTemplateKeywordsRequest> Keywords,
    DateTime StartingDateTime,
    DateTime EndingDateTime,
    int CreatedByUserId,
    string Role
);

public record DocumentTemplateKeywordsRequest(
    string Keyword
);