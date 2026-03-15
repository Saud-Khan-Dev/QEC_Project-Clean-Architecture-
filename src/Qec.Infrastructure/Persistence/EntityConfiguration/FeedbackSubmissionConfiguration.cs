using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Qec.Domain.Entities.cs;

namespace Qec.Infrastructure.Persistence.EntityConfiguration;

public class FeedbackSubmissionConfiguration : IEntityTypeConfiguration<FeedbackSubmission>
{

  public void Configure(EntityTypeBuilder<FeedbackSubmission> builder)
  {
    builder.HasKey(t => t.Id);
    builder.HasOne(f => f.Feedback)
      .WithMany(s => s.FeedbackSubmissions)
      .HasForeignKey(fk => fk.FeedbackId)
      .OnDelete(DeleteBehavior.Cascade);
  }
}