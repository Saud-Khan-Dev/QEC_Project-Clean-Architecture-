using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Qec.Domain.Entities.cs;

namespace Qec.Infrastructure.Persistence.EntityConfiguration;

public class StudentEnrollmentConfiguration : IEntityTypeConfiguration<StudentEnrollment>
{
  public void Configure(EntityTypeBuilder<StudentEnrollment> builder)
  {
    builder.HasKey(k => k.Id);
    builder.HasIndex(h => new { h.Id, h.OrganizationId });
    builder.HasOne(s => s.Student).WithMany(s => s.Enrollments).HasForeignKey(fk => fk.StudentId);
    builder.HasOne(s => s.Class).WithMany(s => s.Enrollments).HasForeignKey(fk => fk.ClassId);
  }
}