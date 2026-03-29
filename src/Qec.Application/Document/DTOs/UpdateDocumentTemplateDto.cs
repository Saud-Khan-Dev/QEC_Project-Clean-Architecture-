using Qec.Domain.Enums.Roles;

namespace Qec.Application.Document.DTOs;

public record UpdateDocumentTemplateDto(
    int OrganizationId,
    int DocumentTemplateId,
    string DocumentTitle,
    string Description,
    IList<UpdateDocumentTemplateKeywordsDto> Keywords,
    DateTime StartingDateTime,
    DateTime EndingDateTime,
    Role Role
    );


public record UpdateDocumentTemplateKeywordsDto(
    int Id,
    string Keyword
    );