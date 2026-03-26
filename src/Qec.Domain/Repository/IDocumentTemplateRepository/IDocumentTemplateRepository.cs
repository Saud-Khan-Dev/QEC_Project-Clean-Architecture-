using Qec.Domain.Entities.cs;
using Qec.Domain.Enums.Roles;

namespace Qec.Domain.Repository.IDocumentTemplateRepository;

public interface IDocumentTemplateRepository
{
    Task CreateDocumentTemplate(DocumentTemplate documentTemplate);
    Task<List<DocumentTemplate>> GetAllDocumentTemplates(int organizationId, Role role);
    Task SaveChangesInDocumentTable();
}