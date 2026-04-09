using Qec.Contract.StudyMaterial.DTOs;
using QecWebApp.UI.Models.StudyMaterial;
using QecWebApp.UI.Services.Abstraction;
using QecWebApp.UI.Services.Shared;

namespace QecWebApp.UI.Services.Implementation;

public class StudyMaterialApi(HttpClient http, IBaseApi api) : IStudyMaterialApi
{
  public async Task<ApiResult<bool>> EditStudyMaterial(StudyMaterialRequest request)
  {
    try
    {
      var response = await http.PutAsJsonAsync(api.GetBaseUrl + "/studyMaterial/update-study-material", request);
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

  public async Task<ApiResult<List<StudyMaterialModel>>> GetAllStudyMaterial(int classId)
  {
    try
    {
      var response = await http.GetAsync(api.GetBaseUrl + $"/studyMaterial/all/{classId}");
      if (!response.IsSuccessStatusCode)
      {
        var message = await response.Content.ReadAsStringAsync();
        return ApiResult<List<StudyMaterialModel>>.Error(message);
      }
      var data = await response.Content.ReadFromJsonAsync<ApiResult<List<StudyMaterialModel>>>() ?? ApiResult<List<StudyMaterialModel>>.Error("Empty Response from server");
      return data;
    }
    catch (HttpRequestException)
    {
      return ApiResult<List<StudyMaterialModel>>.Error("Could not connect to the server. Please check your internet.");
    }
    catch (Exception)
    {
      return ApiResult<List<StudyMaterialModel>>.Error("An unexpected error occurred");

    }
  }

  public async Task<ApiResult<StudyMaterialModel>> GetStudyMaterial(int classId, int studyMaterialId)
  {
    try
    {
      var response = await http.GetAsync(api.GetBaseUrl + $"/studyMaterial/{classId}/{studyMaterialId}");
      if (!response.IsSuccessStatusCode)
      {
        var message = await response.Content.ReadAsStringAsync();
        return ApiResult<StudyMaterialModel>.Error(message);
      }
      var data = await response.Content.ReadFromJsonAsync<ApiResult<StudyMaterialModel>>() ?? ApiResult<StudyMaterialModel>.Error("Empty Response from server");
      return data;
    }
    catch (HttpRequestException)
    {
      return ApiResult<StudyMaterialModel>.Error("Could not connect to the server. Please check your internet.");
    }
    catch (Exception)
    {
      return ApiResult<StudyMaterialModel>.Error("An unexpected error occurred");

    }
  }

  public async Task<ApiResult<bool>> RemoveStudyMaterial(int classId, int studyMaterialId)
  {
    try
    {
      var response = await http.DeleteAsync(api.GetBaseUrl + $"/studyMaterial/{classId}/{studyMaterialId}");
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

  

  public async Task<ApiResult<bool>> UploadStudyMaterial(CreateStudyMaterialRequest request)
  {
    try
    {
      var response = await http.PostAsJsonAsync(api.GetBaseUrl + "/studyMaterial/create-study-material", request);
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