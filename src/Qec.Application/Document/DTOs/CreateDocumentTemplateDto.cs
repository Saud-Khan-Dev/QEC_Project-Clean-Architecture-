using Qec.Domain.Enums.Roles;

namespace Qec.Application.Document.DTOs;

public record CreateDocumentTemplateDto(
    int OrganizationId,
    string DocumentTitle,
    string Description,
    IList<DocumentTemplateKeywordsDto> Keywords,
    DateTime StartingDateTime,
    DateTime EndingDateTime,
    int CreatedByUserId,
    Role Role
    );

public record DocumentTemplateKeywordsDto(

    string Keyword

    );