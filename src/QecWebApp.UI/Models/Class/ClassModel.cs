using System.ComponentModel.DataAnnotations;

namespace QecWebApp.UI.Models.Class;

public class ClassModel
{
    public int OrganizationId { get; set; }
    public int CreatedById { get; set; }

    [Required, MinLength(5, ErrorMessage = "Class name must not less then 5 characters."), MaxLength(100, ErrorMessage = "Class name must not exceed 100 characters.")]
    public string ClassName { get; set; } = string.Empty;
}