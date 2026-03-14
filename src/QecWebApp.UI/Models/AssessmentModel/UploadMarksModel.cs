namespace QecWebApp.UI.Models.AssessmentModel;

public class UploadMarksModel
{
    public int OrganizationId { get; set; }

    public int ClassId { get; set; }

    public int AssessmentId { get; set; }

    public List<StudentMarkModel> StudentMarkDtos { get; set; } = new();
}

public class StudentMarkModel
{
    public int StudentId { get; set; }

    public int ObtainedMarks { get; set; }
}