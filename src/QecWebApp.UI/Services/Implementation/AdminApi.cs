using System.Text.Json;
using QecWebApp.UI.Models.Staff;
using QecWebApp.UI.Services.Abstraction;
using QecWebApp.UI.Services.Shared;

namespace QecWebApp.UI.Services.Implementation;

public class AdminApi(HttpClient http, IBaseApi api) : IAdminApi
{
  public async Task<ApiResult<AcademicPersonResponseModel>> GetAdminById()
  {
    try
    {
      var response = await http.GetAsync(api.GetBaseUrl + $"/admin/get-admin");
      if (!response.IsSuccessStatusCode)
      {
        var message = await response.Content.ReadAsStringAsync();
        return ApiResult<AcademicPersonResponseModel>.Error(message);
      }

      var data = await response.Content.ReadFromJsonAsync<ApiResult<AcademicPersonResponseModel>>() ?? ApiResult<AcademicPersonResponseModel>.Error("Empty Response from server");
      return data;
    }
    catch (HttpRequestException)
    {
      return ApiResult<AcademicPersonResponseModel>.Error(
        "Could not connect to the server. Please check your internet.");
    }
    catch (Exception)
    {
      return ApiResult<AcademicPersonResponseModel>.Error("An unexpected error occurred");
    }
  }

  public async Task<ApiResult<bool>> RemoveUser(int userId)
  {
    try
    {
      var response = await http.DeleteAsync(api.GetBaseUrl + $"/admin/remove-user/{userId}");
      Console.WriteLine(JsonSerializer.Serialize(response));
      if (!response.IsSuccessStatusCode)
      {
        var message = await response.Content.ReadAsStringAsync();
        return ApiResult<bool>.Error(message);
      }
      var data = await response.Content.ReadFromJsonAsync<ApiResult<bool>>() ?? ApiResult<bool>.Error("Empty Response from server");
      return data;
    }
    catch (HttpRequestException)
    {
      return ApiResult<bool>.Error("Could not connect to the server. Please check your internet.");
    }
    catch (Exception)
    {
      return ApiResult<bool>.Error("An unexpected error occurred");
    }
  }

  public async Task<ApiResult<bool>> UpdateProfile(UpdateUserDataRequest request)
  {
    try
    {

      var response = await http.PutAsJsonAsync(api.GetBaseUrl + $"/admin/update-profile", request);
      if (!response.IsSuccessStatusCode)
      {
        var message = await response.Content.ReadAsStringAsync();
        return ApiResult<bool>.Error(message);
      }
      var data = await response.Content.ReadFromJsonAsync<ApiResult<bool>>() ?? ApiResult<bool>.Error("Empty Response from server");
      return data;
    }
    catch (HttpRequestException)
    {
      return ApiResult<bool>.Error("Could not connect to the server. Please check your internet.");
    }
    catch (Exception)
    {
      return ApiResult<bool>.Error("An unexpected error occurred");
    }
  }
}