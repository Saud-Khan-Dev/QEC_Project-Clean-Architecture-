using System.ComponentModel.DataAnnotations;

public class VerifyOTPModel
{
  [Range(1, int.MaxValue, ErrorMessage = "OrganizationId must be greater than 0.")]
  public int OrganizationId { get; set; }

  [Range(1, int.MaxValue, ErrorMessage = "UserId must be greater than 0.")]
  public int UserId { get; set; }

  [Required(ErrorMessage = "OTP is required.")]
  [StringLength(6, MinimumLength = 6,
      ErrorMessage = "OTP must be exactly 6 digits.")]
  [RegularExpression(@"^\d{6}$",
      ErrorMessage = "OTP must contain only numbers.")]
  public string Otp { get; set; } = string.Empty;
}