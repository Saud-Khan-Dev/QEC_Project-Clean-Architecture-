namespace Qec.Application.Organization.DTOs;

public record GetAllOrganizationsDto(
    int Id,
    string Code,
    string Name
);