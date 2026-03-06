using Qec.Contract.Organization.DTOs;
using QecWebApp.UI.Models.Organization;
using QecWebApp.UI.Services.Shared;

namespace QecWebApp.UI.Services.Abstraction;

public interface IOrganizationApi
{
  Task<ApiResult<ResponseOrganizationModel>> CreateOrganization(CreateOrganizationRequest request);
  Task<ApiResult<List<ResponseOrganizationModel>>> GetAllOrganizations();
  Task<ApiResult<ResponseOrganizationModel>> GetOrganizationById(int organizationId);


}