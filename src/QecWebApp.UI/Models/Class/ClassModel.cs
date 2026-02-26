using System.ComponentModel.DataAnnotations;

namespace QecWebApp.UI.Models.Class;

public class ClassModel
{
    public int OraganizationId { get; set; }
    public int CreatedById { get; set; }

    [Required, MaxLength(100, ErrorMessage = "Class name must not exceed 100 characters.")]
    public string ClassName { get; set; } = string.Empty;
}