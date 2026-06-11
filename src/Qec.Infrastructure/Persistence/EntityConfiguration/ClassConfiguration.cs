using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Qec.Domain.Entities.cs;

namespace Qec.Infrastructure.Persistence.EntityConfiguration;

public class ClassConfiguration : IEntityTypeConfiguration<Class>
{
  public void Configure(EntityTypeBuilder<Class> builder)
  {
    builder.HasKey(k => k.Id);
    builder.HasMany(en => en.Enrollments)
      .WithOne(cl => cl.Class)
      .HasForeignKey(fk => fk.ClassId)
       .OnDelete(DeleteBehavior.Restrict);
    builder.HasIndex(h => new { h.Id, h.OrganizationId });
    builder.Property(p => p.ClassName).IsRequired();
    builder.Property(p => p.CreatedById).IsRequired();

  }
}