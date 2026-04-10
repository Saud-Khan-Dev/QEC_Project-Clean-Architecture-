using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class FeedbackAnswersConfiguration : IEntityTypeConfiguration<FeedbackQuestionAnswers>
{
  public void Configure(EntityTypeBuilder<FeedbackQuestionAnswers> builder)
  {
    builder.HasKey(t => t.Id);

    builder.HasOne(a => a.FeedbackSubmission)
                .WithMany(s => s.FeedbackQuestionAnswers)
                .HasForeignKey(a => a.FeedbackSubmissionId)
                .OnDelete(DeleteBehavior.Cascade);

    builder.HasOne<FeedbackQuestions>()
        .WithMany()
        .HasForeignKey(a => a.FeedbackQuestionId)
        .OnDelete(DeleteBehavior.Restrict);
  }
}