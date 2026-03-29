using System.ComponentModel.DataAnnotations;
using QecWebApp.UI.Models.Shared.RoleEnums;

namespace QecWebApp.UI.Models.Document;

public class UpdateDocumentTemplateModel
{
    [Required]
    [Range(1, int.MaxValue, ErrorMessage = "OrganizationId must be greater than 0")]
    public int DocumentTemplateId { get; set; }
    [Required]
    [Range(1, int.MaxValue, ErrorMessage = "OrganizationId must be greater than 0")]
    public int OrganizationId { get; set; }
    [Required][MaxLength(200)] public string DocumentTitle { get; set; } = string.Empty;

    [Required][MaxLength(1000)] public string Description { get; set; } = string.Empty;

    [Required]
    public DateTime StartingDateTime { get; set; }

    [Required, CustomValidation(typeof(UpdateDocumentTemplateModel), nameof(ValidateEndTime))]
    public DateTime EndingDateTime { get; set; }

    [Required]
    public List<KeywordModel> Keywords { get; set; } = new List<KeywordModel>();

    [Required]
    public UserRoles Role { get; set; }

    public static ValidationResult? ValidateEndTime(DateTime endTime, ValidationContext context)
    {
        var instance = (UpdateDocumentTemplateModel)context.ObjectInstance;
        if (endTime <= instance.StartingDateTime)
        {
            return new ValidationResult("EndTime must be after StartTime.");
        }
        return ValidationResult.Success;
    }
}