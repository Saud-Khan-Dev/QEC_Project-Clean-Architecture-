namespace QecWebApp.UI.Models.Course;

public class CourseResponseModel
{
   public int Id { get; set; }
   public int OrganizationId { get; set; }
   public string CourseTitle { get; set; } = string.Empty;
   public string Description { get; set; } = string.Empty;
   public int LectureHours { get; set; }
   public int LabHours { get; set; }
   public int CreatedBy { get; set; }
   public bool IsElective { get; set; }
   public bool IsActive { get; set; }
}