using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Qec.Domain.Entities.cs;

namespace Qec.Infrastructure.Persistence.EntityConfiguration;

public class UserEntityConfiguration : IEntityTypeConfiguration<User>
{
  public void Configure(EntityTypeBuilder<User> builder)
  {
    builder.HasKey(k => k.Id);
    builder.HasIndex(h => new { h.Id, h.OrganizationId });

    builder.HasOne(u => u.Admin)
      .WithOne(u => u.User)
      .HasForeignKey<Admin>(fk => fk.UserId);

    builder.HasOne(u => u.Faculty)
      .WithOne(u => u.User)
      .HasForeignKey<Faculty>(fk => fk.UserId);

    builder.HasOne(u => u.Student)
      .WithOne(u => u.User)
      .HasForeignKey<Student>(fk => fk.UserId);

  }
}