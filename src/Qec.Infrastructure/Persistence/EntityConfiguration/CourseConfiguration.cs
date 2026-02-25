using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Qec.Domain.Entities.cs;

namespace Qec.Infrastructure.Persistence.EntityConfiguration;

public class CourseConfiguration : IEntityTypeConfiguration<Course>
{
       public void Configure(EntityTypeBuilder<Course> builder)
       {
              builder.HasKey(c => c.Id);

              builder.Property(c => c.OrganizationId)
                     .IsRequired();

              builder.Property(c => c.CourseTitle)
                     .IsRequired()
                     .HasMaxLength(200);

              builder.Property(c => c.Description)
                     .HasMaxLength(1000);

              builder.Property(c => c.LectureHours)
                     .IsRequired();

              builder.Property(c => c.LabHours)
                     .IsRequired();

              builder.Property(c => c.IsElective)
                     .IsRequired();

              builder.Property(c => c.IsActive)
                     .IsRequired();

              builder.HasIndex(c => new { c.OrganizationId, c.CourseTitle })
                     .IsUnique();

              
       }
}