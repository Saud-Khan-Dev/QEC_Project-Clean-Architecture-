public class AssignmentSubmission
{

  public AssignmentSubmission(int submittedById, double similarityScore,int assignmentTemplateId)
  {
    SubmittedById = submittedById;
    SimilarityScore = similarityScore;
    AssignmentTemplateId = assignmentTemplateId;
  }
  public int Id { get; set; }
  public int SubmittedById { get; set; }
  public double SimilarityScore { get; set; }
  public int AssignmentTemplateId { get; set; }
  public AssignmentTemplate AssignmentTemplate { get; set; } = null!;

}