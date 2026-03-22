using Qec.Domain.Entities.cs;
using Qec.Domain.Repository.IDocumentTemplateRepository;
using Qec.Infrastructure.Persistence.Data;

namespace Qec.Infrastructure.Persistence.Repository.DocumentTemplateRepository;

public class DocumentTemplateRepository(ApplicationDbContext db) : IDocumentTemplateRepository
{
    public async Task CreateDocumentTemplate(DocumentTemplate documentTemplate)
    {
        await db.DocumentTemplates.AddAsync(documentTemplate);
    }

    public async Task SaveChangesInDocumentTable()
    {
        await db.SaveChangesAsync();
    }
}