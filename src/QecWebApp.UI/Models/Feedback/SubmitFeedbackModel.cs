
using System.ComponentModel.DataAnnotations;
namespace QecWebApp.UI.Models.Feedback;

public class SubmitFeedbackModel
{

    [Range(1, int.MaxValue, ErrorMessage = "FeedbackId must be a valid ID.")]
    public int FeedbackId { get; set; }
    [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5.")]
    public int Rating { get; set; }
    public IList<FeedbackAnswerModel> FeedbackAnswer { get; set; } = new List<FeedbackAnswerModel>();

    [MaxLength(1000, ErrorMessage = "Comment cannot exceed 1000 characters.")]
    public string Comment { get; set; } = string.Empty;
}

public class FeedbackAnswerModel
{
    public int FeedbackQuestionId { get; set; }

    [Required(ErrorMessage = "This answer is required.")]
    public string Answer { get; set; } = string.Empty;
}