namespace Qec.Application.Address.DTO;

public record UpdateAddressDto(
    int Id,
    int OrganizationId,
    string City,
    string Country,
    string StreetNo
);