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
  public async Task<ApiResult<UserAuthResponseModel>> CreateAccountStudent(StudentCreateAccountRequest request)
  {
    try
    {
      var response = await http.PostAsJsonAsync(api.GetBaseUrl + "/auth/student/create-student-account", request);

      if (!response.IsSuccessStatusCode)
      {
        var message = await response.Content.ReadAsStringAsync();
        return ApiResult<UserAuthResponseModel>.Error(message);
      }
      var data = await response.Content.ReadFromJsonAsync<ApiResult<UserAuthResponseModel>>() ?? ApiResult<UserAuthResponseModel>.Error("Empty Response from server");


      return ApiResult<UserAuthResponseModel>.Ok(data.Value);
    }
    catch (HttpRequestException)
    {
      return ApiResult<UserAuthResponseModel>.Error(
        "Could not connect to the server. Please check your internet.");
    }
    catch (Exception)
    {

      return ApiResult<UserAuthResponseModel>.Error("An unexpected error occurred");

    }
  }

  public async Task<ApiResult<UserAuthResponseModel>> CreateAdminAccount(RegisterAcedamicPersonRequest request)
  {
    try
    {
      var response = await http.PostAsJsonAsync(api.GetBaseUrl + "/auth/staff/create-admin", request);

      if (!response.IsSuccessStatusCode)
      {
        var message = await response.Content.ReadAsStringAsync();
        return ApiResult<UserAuthResponseModel>.Error(message);
      }
      var data = await response.Content.ReadFromJsonAsync<ApiResult<UserAuthResponseModel>>() ?? ApiResult<UserAuthResponseModel>.Error("Empty Response from server");


      return ApiResult<UserAuthResponseModel>.Ok(data.Value);
    }
    catch (HttpRequestException)
    {
      return ApiResult<UserAuthResponseModel>.Error(
        "Could not connect to the server. Please check your internet.");
    }
    catch (Exception)
    {

      return ApiResult<UserAuthResponseModel>.Error("An unexpected error occurred");

    }
  }

  public async Task<ApiResult<UserAuthResponseModel>> CreateFacultyAccount(RegisterAcedamicPersonRequest request)
  {
    try
    {
      var response = await http.PostAsJsonAsync(api.GetBaseUrl + "/auth/staff/create-faculty", request);
      if (!response.IsSuccessStatusCode)
      {
        var message = await response.Content.ReadAsStringAsync();
        return ApiResult<UserAuthResponseModel>.Error(message);
      }
      var data = await response.Content.ReadFromJsonAsync<ApiResult<UserAuthResponseModel>>() ?? ApiResult<UserAuthResponseModel>.Error("Empty Response from server");
      return ApiResult<UserAuthResponseModel>.Ok(data.Value);

    }
    catch (HttpRequestException)
    {
      return ApiResult<UserAuthResponseModel>.Error(
        "Could not connect to the server. Please check your internet.");
    }
    catch (Exception)
    {
      return ApiResult<UserAuthResponseModel>.Error("An unexpected error occurred");
    }
  }

  public async Task<ApiResult<bool>> ForgetPassword(ForgetPasswordRequest request)
  {
    try
    {
      var response = await http.PostAsJsonAsync(api.GetBaseUrl + "/auth/forget", request);

      if (!response.IsSuccessStatusCode)
      {
        var message = await response.Content.ReadAsStringAsync();
        return ApiResult<bool>.Error(message);
      }
      var data = await response.Content.ReadFromJsonAsync<ApiResult<bool>>() ?? ApiResult<bool>.Error("Empty Response from server");


      return ApiResult<bool>.Ok(data.Value);
    }
    catch (HttpRequestException)
    {
      return ApiResult<bool>.Error(
        "Could not connect to the server. Please check your internet.");
    }
    catch (Exception)
    {

      return ApiResult<bool>.Error("An unexpected error occurred");

    }
  }

  public async Task<ApiResult<UserAuthResponseModel>> LoginAccountStudent(StudentLoginRequest request)
  {
    try
    {
      var response = await http.PostAsJsonAsync(api.GetBaseUrl + "/auth/student/login", request);

      if (!response.IsSuccessStatusCode)
      {
        var message = await response.Content.ReadAsStringAsync();
        return ApiResult<UserAuthResponseModel>.Error(message);
      }
      var data = await response.Content.ReadFromJsonAsync<ApiResult<UserAuthResponseModel>>() ?? ApiResult<UserAuthResponseModel>.Error("Empty Response from server");


      return ApiResult<UserAuthResponseModel>.Ok(data.Value);
    }
    catch (HttpRequestException)
    {
      return ApiResult<UserAuthResponseModel>.Error(
        "Could not connect to the server. Please check your internet.");
    }
    catch (Exception)
    {

      return ApiResult<UserAuthResponseModel>.Error("An unexpected error occurred");

    }
  }

  public async Task<ApiResult<bool>> ResetPassword(ResetPasswordRequest request)
  {
    try
    {
      var response = await http.PostAsJsonAsync(api.GetBaseUrl + "/auth/reset-password", request);
      if (!response.IsSuccessStatusCode)
      {
        var message = await response.Content.ReadAsStringAsync();
        return ApiResult<bool>.Error(message);
      }
      var data = await response.Content.ReadFromJsonAsync<ApiResult<bool>>() ?? ApiResult<bool>.Error("Empty Response from server");
      return ApiResult<bool>.Ok(data.Value);
    }
    catch (HttpRequestException)
    {
      return ApiResult<bool>.Error(
        "Could not connect to the server. Please check your internet.");
    }
    catch (Exception)
    {

      return ApiResult<bool>.Error("An unexpected error occurred");

    }
  }

  public async Task<ApiResult<UserAuthResponseModel>> StaffLoginAccount(StaffLoginRequest request)
  {
    try
    {
      var response = await http.PostAsJsonAsync(api.GetBaseUrl + "/auth/staff/login", request);
      if (!response.IsSuccessStatusCode)
      {
        var message = await response.Content.ReadAsStringAsync();
        return ApiResult<UserAuthResponseModel>.Error(message);
      }
      var data = await response.Content.ReadFromJsonAsync<ApiResult<UserAuthResponseModel>>() ?? ApiResult<UserAuthResponseModel>.Error("Empty Response from server");
      return ApiResult<UserAuthResponseModel>.Ok(data.Value);
    }
    catch (HttpRequestException)
    {
      return ApiResult<UserAuthResponseModel>.Error(
        "Could not connect to the server. Please check your internet.");
    }
    catch (Exception)
    {

      return ApiResult<UserAuthResponseModel>.Error("An unexpected error occurred");

    }
  }

  public async Task<ApiResult<SuperAdminLoginResponseModel>> SuperAdminLogin(SuperAdminLoginRequest request)
  {
    try
    {
      var response = await http.PostAsJsonAsync(api.GetBaseUrl + "/superAdmin/login", request);
      if (!response.IsSuccessStatusCode)
      {
        var message = await response.Content.ReadAsStringAsync();
        return ApiResult<SuperAdminLoginResponseModel>.Error(message);
      }
      var data = await response.Content.ReadFromJsonAsync<ApiResult<SuperAdminLoginResponseModel>>() ?? ApiResult<SuperAdminLoginResponseModel>.Error("Empty Response from server");
      return ApiResult<SuperAdminLoginResponseModel>.Ok(data.Value);
    }
    catch (HttpRequestException)
    {
      return ApiResult<SuperAdminLoginResponseModel>.Error(
        "Could not connect to the server. Please check your internet.");
    }
    catch (Exception)
    {

      return ApiResult<SuperAdminLoginResponseModel>.Error("An unexpected error occurred");

    }
  }

  public async Task<ApiResult<ForgetPasswordResponseModel>> VerifyOTP(VerifyOTPRequest request)
  {
    try
    {
      var response = await http.PostAsJsonAsync(api.GetBaseUrl + "/auth/otp-verification", request);
      if (!response.IsSuccessStatusCode)
      {
        var message = await response.Content.ReadAsStringAsync();
        return ApiResult<ForgetPasswordResponseModel>.Error(message);
      }
      var data = await response.Content.ReadFromJsonAsync<ApiResult<ForgetPasswordResponseModel>>() ?? ApiResult<ForgetPasswordResponseModel>.Error("Empty Response from server");
      return ApiResult<ForgetPasswordResponseModel>.Ok(data.Value);
    }
    catch (HttpRequestException)
    {
      return ApiResult<ForgetPasswordResponseModel>.Error(
        "Could not connect to the server. Please check your internet.");
    }
    catch (Exception)
    {

      return ApiResult<ForgetPasswordResponseModel>.Error("An unexpected error occurred");

    }
  }
}