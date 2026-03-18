using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Qec.Domain.Entities.cs;

namespace Qec.Infrastructure.Persistence.EntityConfiguration;

public class McqAssessmentOnlineConfiguration : IEntityTypeConfiguration<McqAssessmentOnline>
{
  public void Configure(EntityTypeBuilder<McqAssessmentOnline> builder)
  {
    builder.HasKey(t => t.Id);
    builder.HasIndex(t => new { t.AssessmentId, t.OrganizationId });
  }
}