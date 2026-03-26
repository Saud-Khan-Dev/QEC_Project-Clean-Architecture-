namespace Qec.Application.Address.DTO;

public record AddressResponseDto(
    int Id,
    int OrganizationId,
    string City,
    string Country,
    string StreetNo
);