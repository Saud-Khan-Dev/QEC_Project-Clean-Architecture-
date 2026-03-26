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

    public async Task<List<DocumentTemplate>> GetAllDocumentTemplates(int organizationId, Role role)
    {
        var now = DateTime.Now;

        var query = db.DocumentTemplates
            .Where(d => d.OrganizationId == organizationId
                     && d.StartingDateTime <= now
                     && d.EndingDateTime >= now)
            .Include(d => d.Keywords)
            .AsQueryable();

        // Only filter if NOT Admin
        if (role != Role.Admin)
        {
            query = query.Where(d => d.Role == role);
        }

        return await query.ToListAsync();
    }

    public async Task SaveChangesInDocumentTable()
    {
        await db.SaveChangesAsync();
    }
}