using QecWebApp.UI.Services.Shared;

public interface ISuperAdministrationApi
{
  Task<ApiResult<bool>> RemoveOrganization(int OrganizationId);
}