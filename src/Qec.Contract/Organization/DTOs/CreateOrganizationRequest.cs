namespace Qec.Contract.Organization.DTOs;

public record CreateOrganizationRequest(
  string Name,
  string Code,
  string Description
  );