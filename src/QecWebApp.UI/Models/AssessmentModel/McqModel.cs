using System.ComponentModel.DataAnnotations;

namespace QecWebApp.UI.Models.AssessmentModel;

public class McqModel
{
    [Required(ErrorMessage = "Question text is required.")]
    public string Text { get; set; } = null!;

    [Required(ErrorMessage = "Option A is required.")]
    public string OptionA { get; set; } = null!;

    [Required(ErrorMessage = "Option B is required.")]
    public string OptionB { get; set; } = null!;

    [Required(ErrorMessage = "Option C is required.")]
    public string OptionC { get; set; } = null!;

    [Required(ErrorMessage = "Option D is required.")]
    public string OptionD { get; set; } = null!;

    [Required(ErrorMessage = "Correct option is required.")]
    [RegularExpression("A|B|C|D", ErrorMessage = "Correct option must be A, B, C, or D.")]
    public string CorrectOption { get; set; } = null!;
}