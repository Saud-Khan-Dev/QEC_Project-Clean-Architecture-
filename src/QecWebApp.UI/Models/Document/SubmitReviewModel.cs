using System.ComponentModel.DataAnnotations;

namespace QecWebApp.UI.Models.Document;

public class SubmitReviewModel
{
    [Range(1, int.MaxValue, ErrorMessage = "Id must be greater than 0.")]
    public int Id { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "OrganizationId is required.")]
    public int OrganizationId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "DocumentTemplateId is required.")]
    public int DocumentTemplateId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "SubmittedById is required.")]
    public int SubmittedById { get; set; }

    public bool IsApproved { get; set; }

    [Required(ErrorMessage = "Comment is required.")]
    [MaxLength(500, ErrorMessage = "Comment must not exceed 500 characters.")]
    public string Comment { get; set; } = string.Empty;
}