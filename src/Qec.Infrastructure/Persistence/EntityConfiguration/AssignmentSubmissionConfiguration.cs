using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class AssignmentSubmissionConfiguration : IEntityTypeConfiguration<AssignmentSubmission>
{
  public void Configure(EntityTypeBuilder<AssignmentSubmission> builder)
  {
    builder.HasKey(t => t.Id);
  }
}