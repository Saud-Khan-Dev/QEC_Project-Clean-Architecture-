using System.ComponentModel.DataAnnotations;

namespace QecWebApp.UI.Models.Student;

public class CreateAccountModel
{
    [Required(ErrorMessage = "Organization is required.")]
    public int OrganizationId { get; set; }

    [Required(ErrorMessage = "Name cannot be empty.")]
    [MinLength(3, ErrorMessage = "Name must be at least 3 characters.")]
    [MaxLength(50, ErrorMessage = "Name cannot exceed 50 characters.")]
    [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Name can only contain letters and spaces.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "A valid email address is required.")]
    [EmailAddress(ErrorMessage = "A valid email address is required.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password is required.")]
    [MinLength(8, ErrorMessage = "Password must be at least 8 characters long.")]
    [MaxLength(64, ErrorMessage = "Password cannot exceed 64 characters.")]
    [RegularExpression(
        @"^(?=.*[A-Z])(?=.*[a-z])(?=.*\d)(?=.*[^a-zA-Z0-9])\S{8,64}$",
        ErrorMessage = "Password must contain uppercase, lowercase, number, special character and no spaces."
    )]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Gender is required.")]
    [EnumDataType(typeof(Gender), ErrorMessage = "Invalid Gender value.")]
    public Gender? Gender { get; set; }

    [Required(ErrorMessage = "Phone number is required.")]
    [RegularExpression(@"^\+92\s?\d{10}$", ErrorMessage = "Phone number must be in format +92 3XXXXXXXXX")]
    public string PhoneNumber { get; set; } = string.Empty;
}