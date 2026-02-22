using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Qec.Domain.Entities.cs;

namespace Qec.Infrastructure.Persistence.EntityConfiguration;

public class StudentEntityConfiguration : IEntityTypeConfiguration<Student>
{
  public void Configure(EntityTypeBuilder<Student> builder)
  {
    builder.HasKey(k => k.Id);
  }
}