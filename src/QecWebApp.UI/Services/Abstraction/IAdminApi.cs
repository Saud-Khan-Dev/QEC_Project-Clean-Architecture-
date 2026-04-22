using QecWebApp.UI.Models.Staff;
using QecWebApp.UI.Services.Shared;

namespace QecWebApp.UI.Services.Abstraction
{
  public interface IAdminApi
  {
    Task<ApiResult<AcademicPersonResponseModel>> GetAdminById();
    Task<ApiResult<bool>> UpdateProfile(UpdateUserDataRequest request);
    Task<ApiResult<bool>> RemoveUser(int userId);

  }
}