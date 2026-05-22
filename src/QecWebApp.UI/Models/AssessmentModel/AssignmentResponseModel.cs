using QecWebApp.UI.Models.AssessmentModel;

public class AssignmentResponseModel
{
  public int Id { get; set; }
  public AssessmentResponseModel Assessment { get; set; } = null!;
}