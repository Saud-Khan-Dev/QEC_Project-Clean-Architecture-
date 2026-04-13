using Microsoft.EntityFrameworkCore;
using Qec.Domain.Entities.cs;
using Qec.Domain.Enums.Roles;
using Qec.Domain.Repository.IDocumentTemplateRepository;
using Qec.Infrastructure.Persistence.Data;

namespace Qec.Infrastructure.Persistence.Repository.DocumentTemplateRepository;

public class DocumentTemplateRepository(ApplicationDbContext db) : IDocumentTemplateRepository
{
    public async Task CreateDocumentTemplate(DocumentTemplate documentTemplate)
    {
        await db.DocumentTemplates.AddAsync(documentTemplate);
    }

    public async Task<List<DocumentTemplate>> GetAllDocumentTemplates(int organizationId)
    {
        var now = DateTime.Now;

        var query = db.DocumentTemplates
            .Where(d => d.OrganizationId == organizationId
                     && d.StartingDateTime <= now
                     && d.EndingDateTime >= now)
            .Include(d => d.Keywords)
            .AsQueryable();

        return await query.ToListAsync();
    }

    public async Task<DocumentTemplate?> GetDocumentTemplateWithKeywords(int organizationId, int dTId)
    {
        return await db.DocumentTemplates.Include(d => d.Keywords).FirstOrDefaultAsync(d => d.Id == dTId && d.OrganizationId == organizationId);
    }

    public async Task<DocumentTemplate?> GetDocumentTemplate(int organizationId, int dTId)
    {
        return await db.DocumentTemplates.Include(d => d.Submissions).FirstOrDefaultAsync(d => d.Id == dTId && d.OrganizationId == organizationId);
    }

    public async Task<List<DocumentTemplate>> GetDocumentTemplatesForSubmission(int organizationId, Role role)
    {
        var now = DateTime.Now;

        return await db.DocumentTemplates
                    .Include(d => d.Keywords)
                    .Where(d =>
                            d.OrganizationId == organizationId
                            && d.StartingDateTime <= now
                            && d.EndingDateTime >= now
                            && d.Role == role).ToListAsync()
            ;
    }

    public async Task SaveChangesInDocumentTable()
    {
        await db.SaveChangesAsync();
    }
}