using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Qec.Domain.Entities.cs;

namespace Qec.Infrastructure.Persistence.EntityConfiguration;

public class StudyMaterialConfiguration : IEntityTypeConfiguration<StudyMaterial>
{
  public void Configure(EntityTypeBuilder<StudyMaterial> builder)
  {
    builder.HasKey(t => t.Id);
    builder.HasOne(c => c.Class).WithMany(m => m.StudyMaterials)
    .HasForeignKey(fk => fk.ClassId)
    .OnDelete(DeleteBehavior.Cascade);
  }
}