using System.ComponentModel.DataAnnotations;

namespace QecWebApp.UI.Models.Course;

public class CreateCourseModel
{
    [Required(ErrorMessage = "Organization ID is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "OrganizationId must be a valid ID.")]
    public int OrganizationId { get; set; }

    [Required(ErrorMessage = "Course Title is required.")]
    [StringLength(100, ErrorMessage = "Course Title cannot exceed 100 characters.")]
    public string CourseTitle { get; set; } = string.Empty;

    [Required(ErrorMessage = "Description is required.")]
    [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters.")]
    public string Description { get; set; } = string.Empty;

    [Range(0, 10, ErrorMessage = "Lecture hours must be between 0 and 10.")]
    public int LectureHours { get; set; }

    [Range(0, 10, ErrorMessage = "Lab hours must be between 0 and 10.")]
    public int LabHours { get; set; }

    [Required(ErrorMessage = "Creator ID is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Creator must be a valid ID.")]
    public int CreatedBy { get; set; }

    public bool IsElective { get; set; }

    public bool IsActive { get; set; } = true;
}