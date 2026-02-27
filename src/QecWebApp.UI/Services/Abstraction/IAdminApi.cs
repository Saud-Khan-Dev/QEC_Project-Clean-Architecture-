using Qec.Contract.User.DTOs;
using QecWebApp.UI.Models.Shared;
using QecWebApp.UI.Services.Shared;

namespace QecWebApp.UI.Services.Abstraction
{
  public interface IAdminApi
  {
    Task<ApiResult<AcademicPersonResponseModel>> GetAdminById(int organizationId,int adminId);
    Task<ApiResult<StaffResponseModel>> CreateFaculty(RegisterAcedamicPersonRequest request);
    Task<ApiResult<StaffResponseModel>> CreateAdmin(RegisterAcedamicPersonRequest request);

  }
}