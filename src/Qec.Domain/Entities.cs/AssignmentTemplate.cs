using Qec.Domain.Entities.cs;

public class AssignmentTemplate
{
  public AssignmentTemplate(string relatedContentQuestions)
  {
    RelatedContentQuestions = relatedContentQuestions;
  }
  private AssignmentTemplate() { }
  public int Id { get; set; }
  public string RelatedContentQuestions { get; private set; }
  public int AssessmentId { get; set; }
  public Assessment Assessment { get; set; } = null!;
}