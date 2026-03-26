namespace Qec.Domain.Entities.cs;

public class Address
{

    public Address(string city, string country, string streetNo, int organizationId)
    {
        City = city;
        Country = country;
        StreetNo = streetNo;
        OrganizationId = organizationId;

    }

    private Address()
    {
    }
    public int Id { get; set; }
    public int OrganizationId { get; set; }
    public Organization Organization { get; set; } = null!;
    public string City { get; set; }
    public string Country { get; set; }
    public string StreetNo { get; set; }

}