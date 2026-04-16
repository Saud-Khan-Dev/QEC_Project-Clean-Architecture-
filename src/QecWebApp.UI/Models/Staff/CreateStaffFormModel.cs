using System.ComponentModel.DataAnnotations;

namespace QecWebApp.UI.Models.Staff;

public class CreateStaffFormModel
{
  [Required(ErrorMessage = "Employee ID is required.")]
  [RegularExpression(@"^EMP\d{3}$",
    ErrorMessage = "Employee ID must start with 'EMP' followed by numbers (e.g., EMP100).")]
  [StringLength(10, ErrorMessage = "Employee ID is too long.")]
  public string EmployeeId { get; set; } = string.Empty;

  [Required(ErrorMessage = "Name cannot be empty.")]
  [MinLength(3, ErrorMessage = "Name must be at least 3 characters.")]
  [MaxLength(50, ErrorMessage = "Name cannot exceed 50 characters.")]
  [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Name can only contain letters and spaces.")]
  public string Name { get; set; } = string.Empty;
  [Required(ErrorMessage = "Email is required.")]
  [EmailAddress(ErrorMessage = "A valid email address is required.")]
  public string Email { get; set; } = string.Empty;
  [Required(ErrorMessage = "Password is required.")]
  [StringLength(64, MinimumLength = 8, ErrorMessage = "Password must be between 8 and 64 characters.")]
  [RegularExpression(@"^(?=.*[A-Z])(?=.*[a-z])(?=.*\d)(?=.*[^a-zA-Z0-9])\S+$",
    ErrorMessage = "Password must contain uppercase, lowercase, digit, special character, and no spaces.")]
  public string Password { get; set; } = string.Empty;
  [Required(ErrorMessage = "Qualification is required.")]
  [MaxLength(100, ErrorMessage = "Qualification is too long.")]
  public string Qualification { get; set; } = string.Empty;

  public int OrganizationId { get; set; }
  [Required(ErrorMessage = "Gender is required.")]
  [EnumDataType(typeof(Gender), ErrorMessage = "Invalid Gender value.")]
  public Gender Gender { get; set; }

  [Required(ErrorMessage = "Phone number is required.")]
  [RegularExpression(@"^\+92\s?\d{10}$", ErrorMessage = "Phone number must be in format +92 3XXXXXXXXX")]
  public string PhoneNumber { get; set; } = string.Empty;
}