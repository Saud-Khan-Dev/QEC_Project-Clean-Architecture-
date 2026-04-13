using Microsoft.EntityFrameworkCore;
using Qec.Domain.Entities.cs;
using Qec.Domain.Repository.IDocumentSubmittedRepository;
using Qec.Infrastructure.Persistence.Data;

namespace Qec.Infrastructure.Persistence.Repository.DocumentSubmittedRepository;

public class DocumentSubmittedRepository(ApplicationDbContext db) : IDocumentSubmittedRepository
{
  public async Task<List<DocumentSubmitted>> GetRejectedDocuments(int organizationId, int submittedById)
  {
    return await db.DocumentSubmitteds.Include(d => d.DocumentTemplate)
    .Where(d => d.SubmittedByUserId == submittedById
     && d.DocumentTemplate.OrganizationId == organizationId
     && d.IsRejected
     ).ToListAsync();
  }

  public async Task<DocumentSubmitted?> GetSubmittedDocument(int organizationId, int documentTemplateId, int submittedById)
  {
    return await db.DocumentSubmitteds.FirstOrDefaultAsync(d => d.DocumentTemplateId == documentTemplateId
    && d.DocumentTemplate.OrganizationId == organizationId
    && d.SubmittedByUserId == submittedById
    );
  }

  public async Task SaveChangesInDocumentSubmitttedTable()
  {
    await db.SaveChangesAsync();
  }
}