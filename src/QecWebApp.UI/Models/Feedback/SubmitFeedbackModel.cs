
using System.ComponentModel.DataAnnotations;

namespace QecWebApp.UI.Models.Feedback;

public class SubmitFeedbackModel
{
    [Range(1, int.MaxValue, ErrorMessage = "OrganizationId must be a valid ID.")]
    public int OrganizationId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "FeedbackId must be a valid ID.")]
    public int FeedbackId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "SubmittedBy must be a valid user ID.")]
    public int SubmittedBy { get; set; }

    [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5.")]
    public int Rating { get; set; }

    [MaxLength(1000, ErrorMessage = "Comment cannot exceed 1000 characters.")]
    public string Comment { get; set; } = string.Empty;
}