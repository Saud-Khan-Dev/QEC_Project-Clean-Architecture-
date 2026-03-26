using System.ComponentModel.DataAnnotations;

namespace QecWebApp.UI.Models.Address;

public class AddAddressModel
{
    [Required(ErrorMessage = "Organization is required")]
    [Range(1, int.MaxValue, ErrorMessage = "Invalid Organization")]
    public int OrganizationId { get; set; }

    [Required(ErrorMessage = "City is required")]
    [MaxLength(100, ErrorMessage = "City must not exceed 100 characters")]
    [RegularExpression(@"^[\p{L} .'-]+$", ErrorMessage = "City contains invalid characters")]
    public string City { get; set; } = string.Empty;

    [Required(ErrorMessage = "Country is required")]
    [MaxLength(100, ErrorMessage = "Country must not exceed 100 characters")]
    [RegularExpression(@"^[\p{L} .'-]+$", ErrorMessage = "Country contains invalid characters")]
    public string Country { get; set; } = string.Empty;

    [Required(ErrorMessage = "Street number is required")]
    [MaxLength(50, ErrorMessage = "Street must not exceed 50 characters")]
    public string StreetNo { get; set; } = string.Empty;

}