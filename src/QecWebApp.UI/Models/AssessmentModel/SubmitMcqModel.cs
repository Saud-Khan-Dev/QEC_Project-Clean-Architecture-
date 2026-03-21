using System.ComponentModel.DataAnnotations;

namespace QecWebApp.UI.Models.AssessmentModel;

public class SubmitMcqModel
{
    [Required]
    public int OrganizationId { get; set; }

    [Required]
    public int StudentId { get; set; }

    [Required]
    public int AssessmentId { get; set; }

    [Required]
    public int McqAssessmentOnlineId { get; set; }

    [Required(ErrorMessage = "At least one answer is required.")]
    [MinLength(1, ErrorMessage = "You must answer at least one question.")]
    public List<McqSubmissionAnswerRequestModel> McqSubmissionAnswerDto { get; set; } = new();
}

public class McqSubmissionAnswerRequestModel
{
    [Required]
    public int McqQuestionId { get; set; }

    [Required(ErrorMessage = "Please select an option.")]
    public string SelectedOption { get; set; } = string.Empty;
}