using Qec.Domain.Enums.Assessment;

namespace Qec.Domain.Entities.cs;

public class Assessment
{
    public Assessment(string assessmentTitle, int classId, int baseMarks, int facultyId, Category category)
    {
        AssessmentTitle = assessmentTitle;
        BaseMarks = baseMarks;
        FacultyId = facultyId;
        Category = category;
        ClassId = classId;
    }
    private Assessment() { }
    public int Id { get; set; }
    public string AssessmentTitle { get; set; }
    public int BaseMarks { get; set; }
    public Category Category { get; set; }
    public Class Class { get; set; } = null!;
    public int ClassId { get; set; }
    public int FacultyId { get; set; }
    public Faculty Faculty { get; set; } = null!;
    public DateTime? CreatedAt { get; set; } = DateTime.UtcNow;
    public ICollection<StudentAssessment> StudentAssessments { get; set; }
        = new List<StudentAssessment>();
    public ICollection<AssignmentTemplate> AssignmentTemplates { get; set; }
        = new List<AssignmentTemplate>();
    public McqAssessmentOnline? McqAssessmentOnline { get; set; }

    public void AddAssignmentTemplate(AssignmentTemplate assignmentTemplate, Category category)
    {
        if (category.Equals(Category.Assignment))
        {
            AssignmentTemplates.Add(assignmentTemplate);
        }
        else
        {
            throw new ArgumentException();
        }
    }
}