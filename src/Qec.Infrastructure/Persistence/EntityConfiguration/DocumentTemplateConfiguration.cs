using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Qec.Domain.Entities.cs;

namespace Qec.Infrastructure.Persistence.EntityConfiguration;

public class DocumentTemplateConfiguration : IEntityTypeConfiguration<DocumentTemplate>
{
  public void Configure(EntityTypeBuilder<DocumentTemplate> builder)
  {
    builder.HasKey(t => t.Id);
    builder.HasIndex(t => new{ t.Id ,t.OrganizationId});
    

  }
}