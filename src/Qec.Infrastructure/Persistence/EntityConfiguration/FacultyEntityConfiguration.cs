using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Qec.Domain.Entities.cs;

namespace Qec.Infrastructure.Persistence.EntityConfiguration;

public class FacultyEntityConfiguration : IEntityTypeConfiguration<Faculty>
{
  public void Configure(EntityTypeBuilder<Faculty> builder)
  {
    builder.HasKey(k => k.Id);
    
  }
}