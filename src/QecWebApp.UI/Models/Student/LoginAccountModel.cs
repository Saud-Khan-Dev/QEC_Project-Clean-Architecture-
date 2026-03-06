using System.ComponentModel.DataAnnotations;

namespace QecWebApp.UI.Models.Student;

public class LoginAccountModel
{
    [Required(ErrorMessage = "Organization is required.")]
    public int OrganizationId { get; set; }

    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password is required.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;
}