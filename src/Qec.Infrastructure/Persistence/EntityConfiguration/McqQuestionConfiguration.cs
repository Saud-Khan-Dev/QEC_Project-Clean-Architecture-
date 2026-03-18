using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Qec.Domain.Entities.cs;

namespace Qec.Infrastructure.Persistence.EntityConfiguration;

public class McqQuestionConfiguration : IEntityTypeConfiguration<McqQuestion>
{
  public void Configure(EntityTypeBuilder<McqQuestion> builder)
  {
    builder.HasKey(t => t.Id);
    builder.HasOne(m => m.McqAssessment)
      .WithMany(q => q.McqQuestions)
      .HasForeignKey(fk => fk.McqAssessmentOnlineId)
      .OnDelete(DeleteBehavior.Cascade);
  }
}