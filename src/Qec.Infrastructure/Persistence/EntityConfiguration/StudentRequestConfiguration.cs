using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Qec.Domain.Entities.cs;

namespace Qec.Infrastructure.Persistence.EntityConfiguration;

public class StudentRequestConfiguration : IEntityTypeConfiguration<StudentRequest>
{
  public void Configure(EntityTypeBuilder<StudentRequest> builder)
  {
    builder.HasKey(k => k.Id);
    builder.HasIndex(k => new { k.Id, k.OrganizationId });
  }
}