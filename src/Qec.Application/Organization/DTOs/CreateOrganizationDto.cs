
using Qec.Domain.Enums.OrganizationType;

namespace Qec.Application.Organization.DTOs;

public record CreateOrganizationDto(
  string Name,
  string Code,
  string Description,
  OrganizationType OrganizationType
 
  );