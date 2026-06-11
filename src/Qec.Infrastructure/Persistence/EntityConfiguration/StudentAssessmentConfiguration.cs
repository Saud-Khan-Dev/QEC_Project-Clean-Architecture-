using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Qec.Domain.Entities.cs;

namespace Qec.Infrastructure.Persistence.EntityConfiguration;

public class StudentAssessmentConfiguration : IEntityTypeConfiguration<StudentAssessment>
{
  public void Configure(EntityTypeBuilder<StudentAssessment> builder)
  {
    builder.HasKey(t => t.Id);
    builder.HasIndex(h => new { h.AssessmentId, h.Id });

    builder.HasOne(s => s.Assessment)
        .WithMany(a => a.StudentAssessments)
        .HasForeignKey(fk => fk.AssessmentId)
        .OnDelete(DeleteBehavior.NoAction);
  }
}