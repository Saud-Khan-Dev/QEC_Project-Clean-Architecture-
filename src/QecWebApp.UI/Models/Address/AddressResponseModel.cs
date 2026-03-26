namespace QecWebApp.UI.Models.Address;

public class AddressResponseModel
{
    public int Id { get; set; }
    public int OrganizationId { get; set; }
    public string City { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string StreetNo { get; set; } = string.Empty;
}