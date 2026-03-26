using System.Text.Json;
using Qec.Contract.User.DTOs;
using QecWebApp.UI.Models.Shared;
using QecWebApp.UI.Models.Shared.Classes;
using QecWebApp.UI.Models.Staff;
using QecWebApp.UI.Services.Abstraction;
using QecWebApp.UI.Services.Shared;

namespace QecWebApp.UI.Services.Implementation;

public class AuthApi(HttpClient http, IBaseApi api) : IAuthApi
{
  public async Task<ApiResult<UserResponseModel>> CreateAccountStudent(StudentCreateAccountRequest request)
  {
    try
    {
      var response = await http.PostAsJsonAsync(api.GetBaseUrl + "/auth/student/create-student-account", request);

      if (!response.IsSuccessStatusCode)
      {
        var message = await response.Content.ReadAsStringAsync();
        return ApiResult<UserResponseModel>.Error(message);
      }
      var data = await response.Content.ReadFromJsonAsync<ApiResult<UserResponseModel>>() ?? ApiResult<UserResponseModel>.Error("Empty Response from server");


      return ApiResult<UserResponseModel>.Ok(data.Value);
    }
    catch (HttpRequestException)
    {
      return ApiResult<UserResponseModel>.Error(
        "Could not connect to the server. Please check your internet.");
    }
    catch (Exception)
    {

      return ApiResult<UserResponseModel>.Error("An unexpected error occurred");

    }
  }

  public async Task<ApiResult<UserResponseModel>> CreateAdminAccount(RegisterAcedamicPersonRequest request)
  {
    try
    {
      var response = await http.PostAsJsonAsync(api.GetBaseUrl + "/auth/staff/create-admin", request);

      if (!response.IsSuccessStatusCode)
      {
        var message = await response.Content.ReadAsStringAsync();
        return ApiResult<UserResponseModel>.Error(message);
      }
      var data = await response.Content.ReadFromJsonAsync<ApiResult<UserResponseModel>>() ?? ApiResult<UserResponseModel>.Error("Empty Response from server");


      return ApiResult<UserResponseModel>.Ok(data.Value);
    }
    catch (HttpRequestException)
    {
      return ApiResult<UserResponseModel>.Error(
        "Could not connect to the server. Please check your internet.");
    }
    catch (Exception)
    {

      return ApiResult<UserResponseModel>.Error("An unexpected error occurred");

    }
  }

  public async Task<ApiResult<UserResponseModel>> CreateFacultyAccount(RegisterAcedamicPersonRequest request)
  {
    try
    {
      var response = await http.PostAsJsonAsync(api.GetBaseUrl + "/auth/staff/create-faculty", request);
      if (!response.IsSuccessStatusCode)
      {
        var message = await response.Content.ReadAsStringAsync();
        return ApiResult<UserResponseModel>.Error(message);
      }
      var data = await response.Content.ReadFromJsonAsync<ApiResult<UserResponseModel>>() ?? ApiResult<UserResponseModel>.Error("Empty Response from server");
      return ApiResult<UserResponseModel>.Ok(data.Value);

    }
    catch (HttpRequestException)
    {
      return ApiResult<UserResponseModel>.Error(
        "Could not connect to the server. Please check your internet.");
    }
    catch (Exception)
    {
      return ApiResult<UserResponseModel>.Error("An unexpected error occurred");
    }
  }

  public async Task<ApiResult<UserResponseModel>> LoginAccountStudent(StudentLoginRequest request)
  {
    try
    {
      var response = await http.PostAsJsonAsync(api.GetBaseUrl + "/auth/student/login", request);

      if (!response.IsSuccessStatusCode)
      {
        var message = await response.Content.ReadAsStringAsync();
        return ApiResult<UserResponseModel>.Error(message);
      }
      var data = await response.Content.ReadFromJsonAsync<ApiResult<UserResponseModel>>() ?? ApiResult<UserResponseModel>.Error("Empty Response from server");


      return ApiResult<UserResponseModel>.Ok(data.Value);
    }
    catch (HttpRequestException)
    {
      return ApiResult<UserResponseModel>.Error(
        "Could not connect to the server. Please check your internet.");
    }
    catch (Exception)
    {

      return ApiResult<UserResponseModel>.Error("An unexpected error occurred");

    }
  }

  public async Task<ApiResult<UserResponseModel>> StaffLoginAccount(StaffLoginRequest request)
  {
    try
    {
      var response = await http.PostAsJsonAsync(api.GetBaseUrl + "/auth/staff/login", request);
      Console.WriteLine(JsonSerializer.Serialize(response));
      if (!response.IsSuccessStatusCode)
      {
        var message = await response.Content.ReadAsStringAsync();
        return ApiResult<UserResponseModel>.Error(message);
      }
      var data = await response.Content.ReadFromJsonAsync<ApiResult<UserResponseModel>>() ?? ApiResult<UserResponseModel>.Error("Empty Response from server");
      return ApiResult<UserResponseModel>.Ok(data.Value);
    }
    catch (HttpRequestException)
    {
      return ApiResult<UserResponseModel>.Error(
        "Could not connect to the server. Please check your internet.");
    }
    catch (Exception)
    {

      return ApiResult<UserResponseModel>.Error("An unexpected error occurred");

    }
  }
}