using System.ComponentModel.DataAnnotations;

namespace QecWebApp.UI.Models.AssessmentModel;

public class CreateOnlineAssessmentMcqModel
{
    [Required(ErrorMessage = "Organization ID is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Organization ID must be greater than 0.")]
    public int OrganizationId { get; set; }

    [Required(ErrorMessage = "Assessment details are required.")]
    public CreateAssessmentModel CreateAssessment { get; set; } = null!;

    [Required(ErrorMessage = "MCQs are required.")]
    [MinLength(1, ErrorMessage = "At least one MCQ must be provided.")]
    public IList<McqModel> Mcqs { get; set; } = new List<McqModel>();

    [Required(ErrorMessage = "Duration is required.")]
    [Range(1, 600, ErrorMessage = "Duration must be between 1 and 600 minutes.")]
    public int DurationMinutes { get; set; }

    [Required(ErrorMessage = "Total questions are required.")]
    [Range(1, 1000, ErrorMessage = "Total questions must be at least 1.")]
    public int TotalQuestions { get; set; }

    [Required(ErrorMessage = "Start time is required.")]
    public DateTime StartTimeUtc { get; set; }

    [Required(ErrorMessage = "End time is required.")]
    [CustomValidation(typeof(CreateOnlineAssessmentMcqModel), nameof(ValidateDate))]
    public DateTime EndTimeUtc { get; set; }


    public static ValidationResult? ValidateDate(DateTime endDateTime, ValidationContext context)
    {
        var instance = (CreateOnlineAssessmentMcqModel)context.ObjectInstance;

        if (endDateTime <= instance.StartTimeUtc)
        {
            return new ValidationResult("EndTime must be after StartTime.");
        }

        return ValidationResult.Success;
    }


}