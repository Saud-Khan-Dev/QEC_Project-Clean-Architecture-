using System.ComponentModel.DataAnnotations;

public class ForgetPasswordModel
{
  public int OrganizationId { get; set; }

  [EmailAddress]
  public string Email { get; set; } = string.Empty;
}