using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Qec.Domain.Entities.cs;

namespace Qec.Infrastructure.Persistence.EntityConfiguration;

public class DocumentTemplateKeywordConfiguration : IEntityTypeConfiguration<DocumentTemplateKeyword>
{
  public void Configure(EntityTypeBuilder<DocumentTemplateKeyword> builder)
  {
    builder.HasKey(t => t.Id);
    builder.HasIndex(t => new { t.Id, t.DocumentTemplateId });
    builder.HasOne(d => d.DocumentTemplate).WithMany(k => k.Keywords)
      .HasForeignKey(fk => fk.DocumentTemplateId)
      .OnDelete(DeleteBehavior.Cascade);
  }
}