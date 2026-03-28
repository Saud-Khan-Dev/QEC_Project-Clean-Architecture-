using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Qec.Domain.Entities.cs;

namespace Qec.Infrastructure.Persistence.EntityConfiguration;

public class DocumentSubmittedConfiguration : IEntityTypeConfiguration<DocumentSubmitted>
{
  public void Configure(EntityTypeBuilder<DocumentSubmitted> builder)
  {
    builder.HasKey(x => x.Id);

      builder.Property(x => x.FilePath)
           .IsRequired()
           .HasMaxLength(500);

  
    builder.Property(x => x.SubmittedAt)
           .IsRequired();

  
    builder.Property(x => x.SubmittedByUserId)
           .IsRequired();

    builder.HasOne(x => x.DocumentTemplate)
           .WithMany(t => t.Submissions)
           .HasForeignKey(x => x.DocumentTemplateId)
           .OnDelete(DeleteBehavior.Cascade);

    builder.HasIndex(x => x.DocumentTemplateId);
    builder.HasIndex(x => x.SubmittedByUserId);

  }
}