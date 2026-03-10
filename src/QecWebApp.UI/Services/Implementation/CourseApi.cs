using Qec.Contract.Course.DTOs;
using QecWebApp.UI.Models.Course;
using QecWebApp.UI.Services.Abstraction;
using QecWebApp.UI.Services.Shared;

namespace QecWebApp.UI.Services.Implementation;

public class CourseApi(HttpClient http, IBaseApi api) : ICourseApi
{
  public async Task<ApiResult<CourseResponseModel>> CreateCourse(CreateCourseRequest request)
  {
    try
    {
      var response = await http.PostAsJsonAsync(api.GetBaseUrl + "/course/create-new-course", request);

      if (!response.IsSuccessStatusCode)
      {
        var message = await response.Content.ReadAsStringAsync();
        return ApiResult<CourseResponseModel>.Error(message);
      }

      var data = await response.Content.ReadFromJsonAsync<ApiResult<CourseResponseModel>>() ?? ApiResult<CourseResponseModel>.Error("Empty Response from server");
      return data;
    }
    catch (HttpRequestException)
    {
      return ApiResult<CourseResponseModel>.Error("Could not connect to the server. Please check your internet.");
    }
    catch (Exception)
    {
      return ApiResult<CourseResponseModel>.Error("An unexpected error occurred");

    }
  }

  public async Task<ApiResult<bool>> DeleteCourseById(int organizatioId, int courseId)
  {
    try
    {
      var response = await http.DeleteAsync(api.GetBaseUrl + $"/course/delete-courses/{organizatioId}/{courseId}");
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

  public async Task<ApiResult<List<CourseResponseModel>>> GetAllCourseByCreatedById(int organizatioId, int createdById)
  {
    try
    {
      var response = await http.GetAsync(api.GetBaseUrl + $"/course/get-all-courses/{organizatioId}/{createdById}");
      if (!response.IsSuccessStatusCode)
      {
        var message = await response.Content.ReadAsStringAsync();
        return ApiResult<List<CourseResponseModel>>.Error(message);
      }
      var data = await response.Content.ReadFromJsonAsync<ApiResult<List<CourseResponseModel>>>() ?? ApiResult<List<CourseResponseModel>>.Error("Empty Response from server");
      return data;
    }
    catch (HttpRequestException)
    {
      return ApiResult<List<CourseResponseModel>>.Error("Could not connect to the server. Please check your internet.");
    }
    catch (Exception)
    {
      return ApiResult<List<CourseResponseModel>>.Error("An unexpected error occurred");

    }
  }

  public async Task<ApiResult<CourseResponseModel>> GetCourseByClassId(int organizatioId, int classId)
  {
    try
    {
      var response = await http.GetAsync(api.GetBaseUrl + $"/course/get-all-class-course/{organizatioId}/{classId}");
      if (!response.IsSuccessStatusCode)
      {
        var message = await response.Content.ReadAsStringAsync();
        return ApiResult<CourseResponseModel>.Error(message);
      }
      var data = await response.Content.ReadFromJsonAsync<ApiResult<CourseResponseModel>>() ?? ApiResult<CourseResponseModel>.Error("Empty Response from server");
      return data;
    }
    catch (HttpRequestException)
    {
      return ApiResult<CourseResponseModel>.Error("Could not connect to the server. Please check your internet.");
    }
    catch (Exception)
    {
      return ApiResult<CourseResponseModel>.Error("An unexpected error occurred");

    }
  }

  public async Task<ApiResult<CourseResponseModel>> GetCourseById(int organizatioId, int courseId)
  {
    try
    {
      var response = await http.GetAsync(api.GetBaseUrl + $"/course/get-course/{organizatioId}/{courseId}");
      if (!response.IsSuccessStatusCode)
      {
        var message = await response.Content.ReadAsStringAsync();
        return ApiResult<CourseResponseModel>.Error(message);
      }
      var data = await response.Content.ReadFromJsonAsync<ApiResult<CourseResponseModel>>() ?? ApiResult<CourseResponseModel>.Error("Empty Response from server");
      return data;
    }
    catch (HttpRequestException)
    {
      return ApiResult<CourseResponseModel>.Error("Could not connect to the server. Please check your internet.");
    }
    catch (Exception)
    {
      return ApiResult<CourseResponseModel>.Error("An unexpected error occurred");

    }
  }

  public async Task<ApiResult<CourseResponseModel>> UpdateCourseById(int organizatioId, int courseId, UpdateCourseRequest request)
  {
    try
    {
      var response = await http.PutAsJsonAsync(api.GetBaseUrl + $"/course/edit-courses/{organizatioId}/{courseId}", request);
      if (!response.IsSuccessStatusCode)
      {
        var message = await response.Content.ReadAsStringAsync();
        return ApiResult<CourseResponseModel>.Error(message);
      }
      var data = await response.Content.ReadFromJsonAsync<ApiResult<CourseResponseModel>>() ?? ApiResult<CourseResponseModel>.Error("Empty Response from server");
      return data;
    }
    catch (HttpRequestException)
    {
      return ApiResult<CourseResponseModel>.Error("Could not connect to the server. Please check your internet.");
    }
    catch (Exception)
    {
      return ApiResult<CourseResponseModel>.Error("An unexpected error occurred");

    }
  }
}

