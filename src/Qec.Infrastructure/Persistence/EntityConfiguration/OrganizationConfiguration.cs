using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Qec.Domain.Entities.cs;

namespace Qec.Infrastructure.Persistence.EntityConfiguration;

public class OrganizationConfiguration : IEntityTypeConfiguration<Organization>
{
  public void Configure(EntityTypeBuilder<Organization> builder)
  {
    builder.HasKey(o => o.Id);
    builder.HasIndex(h => new { h.Id, h.Code });

    builder.Property(o => o.Name)
      .IsRequired()
      .HasMaxLength(200);

    builder.HasMany(o => o.Users)
      .WithOne(u => u.Organization)
      .HasForeignKey(u => u.OrganizationId)
      ;
  }
}