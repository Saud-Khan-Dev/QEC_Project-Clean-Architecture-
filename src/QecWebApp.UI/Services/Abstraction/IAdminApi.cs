using QecWebApp.UI.Models.Staff;
using QecWebApp.UI.Services.Shared;

namespace QecWebApp.UI.Services.Abstraction
{
  public interface IAdminApi
  {
    Task<ApiResult<AcademicPersonResponseModel>> GetAdminById(int organizationId, int adminId);


  }
}