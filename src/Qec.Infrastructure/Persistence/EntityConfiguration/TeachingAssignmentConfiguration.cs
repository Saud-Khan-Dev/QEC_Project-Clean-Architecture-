using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Qec.Domain.Entities.cs;

namespace Qec.Infrastructure.Persistence.EntityConfiguration;

public class TeachingAssignmentConfiguration : IEntityTypeConfiguration<TeachingAssignment>
{
       public void Configure(EntityTypeBuilder<TeachingAssignment> builder)
       {
              builder.HasIndex(ta => new { ta.OrganizationId, ta.FacultyId, ta.CourseId, ta.ClassId })
                     .IsUnique();

              builder.HasOne(ta => ta.Course)
                     .WithMany(c => c.TeachingAssignments)
                     .HasForeignKey(ta => ta.CourseId)
                     .OnDelete(DeleteBehavior.Restrict);

              builder.HasOne(ta => ta.Faculty)
                     .WithMany(f => f.TeachingAssignments)
                     .HasForeignKey(ta => ta.FacultyId)
                     .OnDelete(DeleteBehavior.Restrict);

              builder.HasOne(ta => ta.Class)
                     .WithMany(cl => cl.TeachingAssignments)
                     .HasForeignKey(ta => ta.ClassId)
                     .OnDelete(DeleteBehavior.Restrict);


       }
}