using System.Text.Json;
using Qec.Contract.Class.DTOs;
using QecWebApp.UI.Models.Class;
using QecWebApp.UI.Services.Abstraction;
using QecWebApp.UI.Services.Shared;

namespace QecWebApp.UI.Services.Implementation;

public class ClassApi(HttpClient http, IBaseApi api) : IClassApi
{
  public async Task<ApiResult<ClassResponseModel>> CreateClass(ClassRequest request)
  {
    try
    {
      var response = await http.PostAsJsonAsync(api.GetBaseUrl + "/class/create-new-class", request);
      if (!response.IsSuccessStatusCode)
      {
        var message = await response.Content.ReadAsStringAsync();
        return ApiResult<ClassResponseModel>.Error(message);
      }
      var data = await response.Content.ReadFromJsonAsync<ApiResult<ClassResponseModel>>() ?? ApiResult<ClassResponseModel>.Error("Empty Response from server");
      return data;

    }
    catch (HttpRequestException)
    {
      return ApiResult<ClassResponseModel>.Error("Could not connect to the server. Please check your internet.");
    }
    catch (Exception)
    {
      return ApiResult<ClassResponseModel>.Error("An unexpected error occurred");
    }
  }


  public async Task<ApiResult<bool>> DeleteClass(int classId)
  {
    try
    {

      // DELETE http://localhost:4999/api/class/2002/3/delete-class
      var response = await http.DeleteAsync(api.GetBaseUrl + $"/class/{classId}/delete-class");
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

  public async Task<ApiResult<List<ClassResponseModel>>> GetAllClassByFacultyId(int facultyId)
  {
    try
    {
      // api/class/2002/1002/all-classes
      var response = await http.GetAsync(api.GetBaseUrl + $"/class/{facultyId}/all-classes");

      if (!response.IsSuccessStatusCode)
      {
        var message = await response.Content.ReadAsStringAsync();
        return ApiResult<List<ClassResponseModel>>.Error(message);
      }

      var data = await response.Content.ReadFromJsonAsync<ApiResult<List<ClassResponseModel>>>() ?? ApiResult<List<ClassResponseModel>>.Error("Empty Response from server");
      return data;
    }
    catch (HttpRequestException)
    {
      return ApiResult<List<ClassResponseModel>>.Error("Could not connect to the server. Please check your internet.");
    }
    catch (Exception)
    {
      return ApiResult<List<ClassResponseModel>>.Error("An unexpected error occurred");
    }
  }

  public async Task<ApiResult<List<ClassResponseModel>>> GetAllClassByOrgId()
  {
    try
    {

      var response = await http.GetAsync(api.GetBaseUrl + $"/class/all-classes");

      
      if (!response.IsSuccessStatusCode)
      {
        var message = await response.Content.ReadAsStringAsync();
        return ApiResult<List<ClassResponseModel>>.Error(message);
      }

      var data = await response.Content.ReadFromJsonAsync<ApiResult<List<ClassResponseModel>>>() ?? ApiResult<List<ClassResponseModel>>.Error("Empty Response from server");
      return data;
    }
    catch (HttpRequestException)
    {
      return ApiResult<List<ClassResponseModel>>.Error("Could not connect to the server. Please check your internet.");
    }
    catch (Exception)
    {
      return ApiResult<List<ClassResponseModel>>.Error("An unexpected error occurred");
    }
  }

  public async Task<ApiResult<ClassResponseModel>> GetClass(int classId)
  {
    try
    {
      // GET  http://localhost:4999/api/class/1/get-class
      var response = await http.GetAsync(api.GetBaseUrl + $"/class/{classId}/get-class");
      // var jsonString = await response.Content.ReadAsStringAsync();
      // Console.WriteLine("API Response Body: " + jsonString);
      if (!response.IsSuccessStatusCode)
      {
        var message = await response.Content.ReadAsStringAsync();
        return ApiResult<ClassResponseModel>.Error(message);
      }

      var data = await response.Content.ReadFromJsonAsync<ApiResult<ClassResponseModel>>() ?? ApiResult<ClassResponseModel>.Error("Empty Response from server");
      return data;
    }
    catch (HttpRequestException)
    {
      return ApiResult<ClassResponseModel>.Error("Could not connect to the server. Please check your internet.");
    }
    catch (Exception)
    {
      return ApiResult<ClassResponseModel>.Error("An unexpected error occurred");
    }

  }

  public async Task<ApiResult<ClassResponseModel>> UpdateClass(int classId, ClassRequest request)
  {
    try
    {
      var response = await http.PutAsJsonAsync(api.GetBaseUrl + $"/class/{classId}update-class", request);
      if (!response.IsSuccessStatusCode)
      {
        var message = await response.Content.ReadAsStringAsync();
        return ApiResult<ClassResponseModel>.Error(message);
      }
      var data = await response.Content.ReadFromJsonAsync<ApiResult<ClassResponseModel>>() ?? ApiResult<ClassResponseModel>.Error("Empty Response from server");
      return data;

    }
    catch (HttpRequestException)
    {
      return ApiResult<ClassResponseModel>.Error("Could not connect to the server. Please check your internet.");
    }
    catch (Exception)
    {
      return ApiResult<ClassResponseModel>.Error("An unexpected error occurred");
    }
  }
}