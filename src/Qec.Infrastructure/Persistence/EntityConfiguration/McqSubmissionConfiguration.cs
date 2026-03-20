using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Qec.Domain.Entities.cs;

namespace Qec.Infrastructure.Persistence.EntityConfiguration;

public class McqSubmissionConfiguration : IEntityTypeConfiguration<McqSubmission>
{
  public void Configure(EntityTypeBuilder<McqSubmission> builder)
  {
    builder.HasKey(t => t.Id);
  }
}