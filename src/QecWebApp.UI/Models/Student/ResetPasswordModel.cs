using System.ComponentModel.DataAnnotations;

public class ResetPasswordModel
{
  [Required(ErrorMessage = "Organization is required.")]

  public int OrganizationId { get; set; } = default!;
  [Required(ErrorMessage = "User Id is required.")]

  public int UserId { get; set; } = default!;


  [Required(ErrorMessage = "Password is required.")]
  [MinLength(8, ErrorMessage = "Password must be at least 8 characters long.")]
  [MaxLength(64, ErrorMessage = "Password cannot exceed 64 characters.")]
  [RegularExpression(
          @"^(?=.*[A-Z])(?=.*[a-z])(?=.*\d)(?=.*[^a-zA-Z0-9])\S{8,64}$",
          ErrorMessage = "Password must contain uppercase, lowercase, number, special character and no spaces."
      )]
  public string NewPassword { get; set; } = default!;

}