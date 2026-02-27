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

 
  public async Task<ApiResult<int>> DeleteClass(int organizationId, int classId)
  {
    try
    {
      var response = await http.DeleteAsync($"/class/{organizationId}/{classId}/delete-class");
      if (!response.IsSuccessStatusCode)
      {
        var message = await response.Content.ReadAsStringAsync();
        return ApiResult<int>.Error(message);
      }

      var data = await response.Content.ReadFromJsonAsync<ApiResult<int>>() ?? ApiResult<int>.Error("Empty Response from server");
      return data;
    }
    catch (HttpRequestException)
    {
      return ApiResult<int>.Error("Could not connect to the server. Please check your internet.");
    }
    catch (Exception)
    {
      return ApiResult<int>.Error("An unexpected error occurred");
    }
  }

  public async Task<ApiResult<List<ClassResponseModel>>> GetAllClassByFacultyId(int organizationId, int facultyId)
  {
    try
    {
      var response = await http.GetAsync($"/class/{organizationId}/{facultyId}/all-classes");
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

  public async Task<ApiResult<ClassResponseModel>> GetClass(int organizationId, int classId)
  {
    try
    {
      var response = await http.GetAsync(api.GetBaseUrl + $"/class/{organizationId}/{classId}/get-class");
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

  public async Task<ApiResult<ClassResponseModel>> UpdateClass(int organizationId, int classId, ClassRequest request)
  {
    try
    {
      var response = await http.PutAsJsonAsync(api.GetBaseUrl + $"/class/{organizationId}/{classId}update-class", request);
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