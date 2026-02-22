using System.ComponentModel.DataAnnotations;

namespace Qec.Contract.User.DTOs;

public record RegisterAcedamicPersonRequest(
 [Required(ErrorMessage = "Employee ID is required.")]
  [RegularExpression(@"^EMP\d{3}$", ErrorMessage = "Employee ID must start with 'EMP' followed by numbers (e.g., EMP100).")]
  [StringLength(10, ErrorMessage = "Employee ID is too long.")]
  string EmployeeId,

  [Required(ErrorMessage = "Name cannot be empty.")]
  [MinLength(3, ErrorMessage = "Name must be at least 3 characters.")]
  [MaxLength(50, ErrorMessage = "Name cannot exceed 50 characters.")]
  [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Name can only contain letters and spaces.")]
  string Name,

  [Required(ErrorMessage = "Email is required.")]
  [EmailAddress(ErrorMessage = "A valid email address is required.")]
  string Email,

  [Required(ErrorMessage = "Password is required.")]
  [StringLength(64, MinimumLength = 8, ErrorMessage = "Password must be between 8 and 64 characters.")]
  [RegularExpression(@"^(?=.*[A-Z])(?=.*[a-z])(?=.*\d)(?=.*[^a-zA-Z0-9])\S+$",
     ErrorMessage = "Password must contain uppercase, lowercase, digit, special character, and no spaces.")]
  string Password,

  [Required(ErrorMessage = "Qualification is required.")]
  [MaxLength(100, ErrorMessage = "Qualification is too long.")]
  string Qualification
);