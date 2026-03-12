using Qec.Contract.Assessment.DTOs;
using QecWebApp.UI.Services.Abstraction;
using QecWebApp.UI.Services.Shared;

namespace QecWebApp.UI.Services.Implementation;

public class AssessmentApi(HttpClient http, IBaseApi api) : IAssessmentApi
{
  public async Task<ApiResult<bool>> CreateAssessment(CreateAssessmentRequest request)
  {
    try
    {
      var response = await http.PostAsJsonAsync(api.GetBaseUrl + "/assessment/create-assessment", request);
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