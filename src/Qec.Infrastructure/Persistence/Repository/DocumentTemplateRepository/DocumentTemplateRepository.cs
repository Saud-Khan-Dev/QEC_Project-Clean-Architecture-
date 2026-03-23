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

    public async Task<List<DocumentTemplate>> GetAllTemplatesForSubmission(int organizationId, Role role)
    {
        var now = DateTime.Now;
        var docTemplates = db.DocumentTemplates
        .Where(d => d.OrganizationId == organizationId
        && d.StartingDateTime <= now
        && d.EndingDateTime >= now
        )
        .AsQueryable();

        switch (role)
        {
            case Role.Student:
                docTemplates = docTemplates.Where(d => d.Role == Role.Student);
                break;

            case Role.Faculty:
                docTemplates = docTemplates.Where(d => d.Role == Role.Faculty);

                break;

            case Role.Admin:
                docTemplates = docTemplates.Where(d => d.Role == Role.Admin);
                break;
        }

        return await docTemplates.ToListAsync();

    }

    public async Task SaveChangesInDocumentTable()
    {
        await db.SaveChangesAsync();
    }
}