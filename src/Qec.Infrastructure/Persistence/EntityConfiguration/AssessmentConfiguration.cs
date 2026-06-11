using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Qec.Domain.Entities.cs;

namespace Qec.Infrastructure.Persistence.EntityConfiguration;

public class AssessmentConfiguration : IEntityTypeConfiguration<Assessment>
{
    public void Configure(EntityTypeBuilder<Assessment> builder)
    {
        builder.HasKey(t => t.Id);

        builder.HasOne(c => c.Class)
            .WithMany(c => c.Assessments)
            .HasForeignKey(fk => fk.ClassId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(a => a.Faculty)
            .WithMany(f => f.Assessments)
            .HasForeignKey(a => a.FacultyId)
            .OnDelete(DeleteBehavior.NoAction); 

        builder.HasMany(a => a.StudentAssessments)
            .WithOne(sa => sa.Assessment)
            .HasForeignKey(sa => sa.AssessmentId)
            .OnDelete(DeleteBehavior.NoAction); 
    }
}