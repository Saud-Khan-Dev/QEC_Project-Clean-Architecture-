using Qec.Contract.Organization.DTOs;
using QecWebApp.UI.Models.Organization;
using QecWebApp.UI.Services.Shared;

namespace QecWebApp.UI.Services.Abstraction;

public interface IOrganization
{
  Task<ApiResult<ResponseOrganizationModel>> CreateOrganization(CreateOrganizationRequest request);
}