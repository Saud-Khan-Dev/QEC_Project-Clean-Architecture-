
namespace Qec.Contract.Document.DTOs;

public record UpdateDocumentTemplateRequest(
    int OrganizationId,
    int DocumentTemplateId,
    string DocumentTitle,
    string Description,
    List<UpdateDocumentTemplateKeywordsDto> Keywords,
    DateTime StartingDateTime,
    DateTime EndingDateTime,
    string Role
    );

public record UpdateDocumentTemplateKeywordsDto(
int Id,
string Keyword
);