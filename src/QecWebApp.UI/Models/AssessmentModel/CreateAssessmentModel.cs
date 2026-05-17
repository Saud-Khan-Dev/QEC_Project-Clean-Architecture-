using System.ComponentModel.DataAnnotations;
using QecWebApp.UI.Models.Shared.AssessmentsEnum;

namespace QecWebApp.UI.Models.AssessmentModel;

public class CreateAssessmentModel
{
  [Required(ErrorMessage = "Assessment title is required.")]
  [StringLength(100, ErrorMessage = "Assessment title cannot exceed 100 characters.")]
  public string AssessmentTitle { get; set; } = string.Empty;

  [Range(1, int.MaxValue, ErrorMessage = "Base marks must be greater than 0.")]
  public int BaseMarks { get; set; }

  [Range(1, int.MaxValue, ErrorMessage = "Faculty Id must be a valid positive number.")]
  public int FacultyId { get; set; }

  [Range(1, int.MaxValue, ErrorMessage = "Organization Id must be a valid positive number.")]
  public int OrganizationId { get; set; }

  [Range(1, int.MaxValue, ErrorMessage = "Class Id must be a valid positive number.")]
  public int ClassId { get; set; }

  [Required(ErrorMessage = "Category is required.")]
  [EnumDataType(typeof(AssessmentCategory), ErrorMessage = "Category must be a valid enum value.")]
  public AssessmentCategory Category { get; set; }
  public string? AssignmentTemplateQuestions { get; set; }
}