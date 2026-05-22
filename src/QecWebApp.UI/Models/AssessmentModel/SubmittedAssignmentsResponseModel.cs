public class SubmittedAssignmentsResponseModel
{
  public int Id { get; set; }
  public int SubmittedById { get; set; }
  public double SimilarityScore { get; set; }
  public int AssignmentTemplateId { get; set; }
}