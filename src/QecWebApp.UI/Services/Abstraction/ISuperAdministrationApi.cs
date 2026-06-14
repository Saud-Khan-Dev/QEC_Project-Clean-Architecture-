using QecWebApp.UI.Models.Organization;
using QecWebApp.UI.Services.Shared;

public interface ISuperAdministrationApi
{
  Task<ApiResult<List<ResponseOrganizationModel>>> GetAllOrganizations();
  Task<ApiResult<bool>> RemoveOrganization(int OrganizationId);
}