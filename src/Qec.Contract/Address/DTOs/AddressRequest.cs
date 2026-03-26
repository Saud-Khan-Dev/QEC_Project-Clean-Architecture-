namespace Qec.Contract.Address.DTOs;

public record AddressRequest(
    int OrganizationId,
    string City,
    string Country,
    string StreetNo
);