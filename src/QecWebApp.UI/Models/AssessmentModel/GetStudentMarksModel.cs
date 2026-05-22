namespace QecWebApp.UI.Models.AssessmentModel;

public class GetStudentMarksModel
{
    public int Id { get; set; }

    public int StudentId { get; set; }

    public double ObtainedMarks { get; set; }

    public AssessmentResponseModel Assessment { get; set; } = default!;
}