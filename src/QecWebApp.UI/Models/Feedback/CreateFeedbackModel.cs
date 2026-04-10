using System.ComponentModel.DataAnnotations;

namespace QecWebApp.UI.Models.Feedback;

public class CreateFeedbackModel
{
    [Required(ErrorMessage = "Title is required.")]
    [MaxLength(200, ErrorMessage = "Title cannot exceed 200 characters.")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Message is required.")]
    [MaxLength(1000, ErrorMessage = "Message cannot exceed 1000 characters.")]
    public string Message { get; set; } = string.Empty;

    [Required(ErrorMessage = "Target is required.")]
    public string Target { get; set; } = string.Empty;

    [Required(ErrorMessage = "Subject is required.")]
    public string Subject { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "CreatedBy must be a valid user ID.")]
    public int CreatedBy { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "OrganizationId must be a valid organization ID.")]
    public int OrganizationId { get; set; }

    [MinLength(1, ErrorMessage = "At least one question is required")]
    public IList<FeedbackQuestion> FeedbackQuestions { get; set; } = new List<FeedbackQuestion>();

    [Required(ErrorMessage = "StartTime is required.")]
    [DataType(DataType.DateTime)]
    public DateTime StartTime { get; set; }

    [Required(ErrorMessage = "EndTime is required.")]
    [DataType(DataType.DateTime)]
    [CustomValidation(typeof(CreateFeedbackModel), nameof(ValidateEndTime))]
    public DateTime EndTime { get; set; }

    // Custom validator for EndTime > StartTime
    public static ValidationResult? ValidateEndTime(DateTime endTime, ValidationContext context)
    {
        var instance = (CreateFeedbackModel)context.ObjectInstance;
        if (endTime <= instance.StartTime)
        {
            return new ValidationResult("EndTime must be after StartTime.");
        }
        return ValidationResult.Success;
    }
}


public record FeedbackQuestion(
string Question
);

