using QecWebApp.UI.Models.Shared;

namespace QecWebApp.UI.Services.Abstraction
{
  public interface IAdminApi
  {
    Task<AcademicPersonResponseModel?> GetAdminById(int adminId);
  }
}