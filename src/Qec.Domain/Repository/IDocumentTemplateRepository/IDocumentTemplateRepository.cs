using Qec.Domain.Entities.cs;
using Qec.Domain.Enums.Roles;

namespace Qec.Domain.Repository.IDocumentTemplateRepository;

public interface IDocumentTemplateRepository
{
    Task CreateDocumentTemplate(DocumentTemplate documentTemplate);
    Task<DocumentTemplate?> GetDocumentTemplate(int organizationId, int dtId);
    Task<DocumentTemplate?> GetDocumentTemplateWithKeywords(int organizationId, int dtId);

    Task<List<DocumentTemplate>> GetAllDocumentTemplates(int organizationId);
    Task<List<DocumentTemplate>> GetDocumentTemplatesForSubmission(int organizationId, Role role);
    Task SaveChangesInDocumentTable();
}
