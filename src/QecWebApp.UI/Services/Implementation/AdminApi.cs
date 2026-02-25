using System.Text.Json;
using Qec.Contract.User.DTOs;
using QecWebApp.UI.Models.Shared;
using QecWebApp.UI.Services.Abstraction;
using QecWebApp.UI.Services.Shared;

namespace QecWebApp.UI.Services.Implementation;

public class AdminApi(HttpClient http, IBaseApi api) : IAdminApi
{
  public async Task<ApiResult<StaffResponseModel>> CreateAdmin(RegisterAcedamicPersonRequest request)
  {
    try
    {
      var response = await http.PostAsJsonAsync(api.GetBaseUrl + "/user/create-admin", request);
      Console.WriteLine(JsonSerializer.Serialize(response.Content));
      if (!response.IsSuccessStatusCode)
      {
        var message = await response.Content.ReadAsStringAsync();
        return ApiResult<StaffResponseModel>.Error(message);
      }
      var data = await response.Content.ReadFromJsonAsync<ApiResult<StaffResponseModel>>() ?? ApiResult<StaffResponseModel>.Error("Empty Response from server");


      return ApiResult<StaffResponseModel>.Ok(data.Value);
    }
    catch (HttpRequestException)
    {
      return ApiResult<StaffResponseModel>.Error(
        "Could not connect to the server. Please check your internet.");
    }
    catch (Exception)
    {

      return ApiResult<StaffResponseModel>.Error("An unexpected error occurred");

    }
  }

  public async Task<ApiResult<StaffResponseModel>> CreateFaculty(RegisterAcedamicPersonRequest request)
  {
    try
    {
      var response = await http.PostAsJsonAsync(api.GetBaseUrl + "/user/create-faculty", request);
      if (!response.IsSuccessStatusCode)
      {
        var message = await response.Content.ReadAsStringAsync();
        return ApiResult<StaffResponseModel>.Error(message);
      }
      var data = await response.Content.ReadFromJsonAsync<ApiResult<StaffResponseModel>>() ?? ApiResult<StaffResponseModel>.Error("Empty Response from server");
      return ApiResult<StaffResponseModel>.Ok(data.Value);

    }
    catch (HttpRequestException)
    {
      return ApiResult<StaffResponseModel>.Error(
        "Could not connect to the server. Please check your internet.");
    }
    catch (Exception)
    {
      return ApiResult<StaffResponseModel>.Error("An unexpected error occurred");
    }
  }


  public async Task<ApiResult<AcademicPersonResponseModel>> GetAdminById(int adminId)
  {
    try
    {
      var response = await http.GetAsync(api.GetBaseUrl + $"/user/get-admin/{adminId}");

      if (!response.IsSuccessStatusCode)
      {
        var message = await response.Content.ReadAsStringAsync();
        return ApiResult<AcademicPersonResponseModel>.Error(message);
      }

      var data = await response.Content.ReadFromJsonAsync<ApiResult<AcademicPersonResponseModel>>() ?? ApiResult<AcademicPersonResponseModel>.Error("Empty Response from server");
      return ApiResult<AcademicPersonResponseModel>.Ok(data.Value);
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
}