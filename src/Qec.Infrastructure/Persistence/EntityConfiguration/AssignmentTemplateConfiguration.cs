using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class AssignmentTemplateConfiguration : IEntityTypeConfiguration<AssignmentTemplate>
{
  public void Configure(EntityTypeBuilder<AssignmentTemplate> builder)
  {
    builder.HasKey(t => t.Id);
    builder.HasOne(a => a.Assessment).WithMany(a => a.AssignmentTemplates)
    .HasForeignKey(fk => fk.AssessmentId)
    .OnDelete(DeleteBehavior.Cascade);
  }
}