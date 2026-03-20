namespace Qec.Domain.Entities.cs;

public class McqSubmission
{
    public McqSubmission(int studentId, int mcqAssessmentOnlineId, int obtainedMarks)
    {
        StudentId = studentId;
        McqAssessmentOnlineId = mcqAssessmentOnlineId;
        ObtainedMarks = obtainedMarks;
    }

    private McqSubmission() { }
    public int Id { get; set; }
    public int StudentId { get; set; }
    public int McqAssessmentOnlineId { get; set; }
    public McqAssessmentOnline McqAssessmentOnline { get; set; } = null!;
    public int ObtainedMarks { get; set; }
    public ICollection<McqSubmissionAnswer> McqSubmissionAnswers { get; set; } = new List<McqSubmissionAnswer>();

}