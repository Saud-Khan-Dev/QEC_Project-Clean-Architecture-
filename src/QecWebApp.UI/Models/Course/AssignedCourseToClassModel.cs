namespace QecWebApp.UI.Models.Course;

public class AssignedCourseToClassModel
{
    public int Id { get; set; }
    public CourseDto CourseDto { get; set; } = new CourseDto();
    public ClassDto ClassDto { get; set; } = new ClassDto();
}

public class CourseDto
{
    public int CourseId { get; set; }
    public string CourseName { get; set; } = string.Empty;
}

public class ClassDto
{
    public int ClassId { get; set; }
    public string ClassName { get; set; } = string.Empty;
}