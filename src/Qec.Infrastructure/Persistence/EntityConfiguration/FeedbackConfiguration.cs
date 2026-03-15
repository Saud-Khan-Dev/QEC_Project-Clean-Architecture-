using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Qec.Domain.Entities.cs;

namespace Qec.Infrastructure.Persistence.EntityConfiguration;

public class FeedbackConfiguration : IEntityTypeConfiguration<Feedback>
{
  public void Configure(EntityTypeBuilder<Feedback> builder)
  {
    builder.HasKey(t => t.Id);
    builder.HasIndex(t => new { t.Id, t.OrganizationId });
  }
}