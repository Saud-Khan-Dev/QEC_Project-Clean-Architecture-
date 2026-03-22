using Qec.Domain.Entities.cs;

namespace Qec.Domain.Repository.IDocumentTemplateRepository;

public interface IDocumentTemplateRepository
{
    Task CreateDocumentTemplate(DocumentTemplate documentTemplate);
    Task SaveChangesInDocumentTable();
}