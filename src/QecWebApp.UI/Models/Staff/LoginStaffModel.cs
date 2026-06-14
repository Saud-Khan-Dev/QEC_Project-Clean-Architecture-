using System.ComponentModel.DataAnnotations;

namespace QecWebApp.UI.Models.Staff;

public class LoginStaffModel
{
    [Required(ErrorMessage = "Provide valid Id")]
    [Range(1, int.MaxValue, ErrorMessage = "Provide valid Id")]
    public int OrganizationId { get; set; }

    [Required(ErrorMessage = "Employee ID is required.")]
    [RegularExpression(@"^EMP\d{3}$",
        ErrorMessage = "Employee ID must start with 'EMP' followed by numbers (e.g., EMP100).")]
    [MaxLength(10, ErrorMessage = "Employee ID is too long.")]
    public string EmployeeId { get; set; } = string.Empty;

    [Required(ErrorMessage = "A valid email address is required.")]
    [EmailAddress(ErrorMessage = "A valid email address is required.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password is required.")]
    // [MinLength(8, ErrorMessage = "Password must be at least 8 characters long.")]
    // [MaxLength(64, ErrorMessage = "Password cannot exceed 64 characters.")]
    // [RegularExpression(@"^(?=.*[A-Z])(?=.*[a-z])(?=.*\d)(?=.*[^a-zA-Z0-9])\S+$",
    //     ErrorMessage = "Password must contain uppercase, lowercase, digit, special character, and no spaces.")]
    public string Password { get; set; } = string.Empty;
}