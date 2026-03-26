using System.ComponentModel.DataAnnotations;

namespace QecWebApp.UI.Models.Organization;

public class CreateOrganizationModel
{
  [Required(ErrorMessage = "Organization name is required.")]
  [StringLength(200, MinimumLength = 3, ErrorMessage = "Organization name must be between 3 and 200 characters.")]
  public string Name { get; set; } = string.Empty;

  [Required(ErrorMessage = "Organization code is required.")]
  [StringLength(20, MinimumLength = 5, ErrorMessage = "Organization code must be between 5 and 20 characters.")]
  [RegularExpression(
    @"^[A-Z]+-\d+$",
    ErrorMessage = "Code must be in format STAN-101 (uppercase letters, hyphen, numbers)."
)]
  public string Code { get; set; } = string.Empty;

  [Required(ErrorMessage = "Organization description is required.")]
  [StringLength(1000, MinimumLength = 10, ErrorMessage = "Organization description must be between 10 and 1000 characters.")]
  public string Description { get; set; } = string.Empty;
  public OrganizationType OrganizationType { get; set; }

}
