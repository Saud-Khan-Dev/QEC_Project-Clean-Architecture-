namespace Qec.Contract.Address.DTOs;

public  record UpdateAddressRequest(
    int Id,
    int OrganizationId,
    string City,
    string Country,
    string StreetNo
    );