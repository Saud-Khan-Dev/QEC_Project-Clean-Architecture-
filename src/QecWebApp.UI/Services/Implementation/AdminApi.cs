using System.Text.Json;
using QecWebApp.UI.Models.Shared;
using QecWebApp.UI.Services.Abstraction;

namespace QecWebApp.UI.Services.Implementation;

public class AdminApi(HttpClient http, BaseApi api) : IAdminApi
{
  public async Task<AcademicPersonResponseModel?> GetAdminById(int adminId)
  {
    try
    {
      var response = await http.GetAsync(api.GetBaseUrl + $"/user/get-admin/{adminId}");
      Console.WriteLine(JsonSerializer.Serialize(response.StatusCode));
      return null;
    }
    catch (Exception e)
    {
      Console.WriteLine(e);
      throw;
    }
  }
}