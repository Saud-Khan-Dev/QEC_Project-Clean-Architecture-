namespace Qec.Application.Address.DTO;

public record AddressDto(
    int OrganizationId,
    string City,
    string Country,
    string StreetNo
);