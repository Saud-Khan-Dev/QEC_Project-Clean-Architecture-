using Microsoft.AspNetCore.WebUtilities;
using Qec.Contract.Feedback.DTOs;
using QecWebApp.UI.Models.Feedback;
using QecWebApp.UI.Services.Abstraction;
using QecWebApp.UI.Services.Shared;

namespace QecWebApp.UI.Services.Implementation;

public class FeedbackApi(HttpClient http, IBaseApi api) : IFeedbackApi
{
  public async Task<ApiResult<bool>> CreateFeedback(CreateFeedbackRequest request)
  {
    try
    {
      var response = await http.PostAsJsonAsync(api.GetBaseUrl + "/feedback/create-feedback", request);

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

  public async Task<ApiResult<List<FeedbackResponseModel>>> GetFeedbackTemplateForFaculty(int organizationId, int userId)
  {
    try
    {
      var response = await http.GetAsync(api.GetBaseUrl + "/feedback/1/1/faculties/get-feedback-for-submission");

      if (!response.IsSuccessStatusCode)
      {
        var message = await response.Content.ReadAsStringAsync();
        return ApiResult<List<FeedbackResponseModel>>.Error(message);
      }

      var data = await response.Content.ReadFromJsonAsync<ApiResult<List<FeedbackResponseModel>>>() ?? ApiResult<List<FeedbackResponseModel>>.Error("Empty Response from server");
      return data;

    }
    catch (HttpRequestException)
    {
      return ApiResult<List<FeedbackResponseModel>>.Error("Could not connect to the server. Please check your internet.");
    }
    catch (Exception)
    {
      return ApiResult<List<FeedbackResponseModel>>.Error("An unexpected error occurred");

    }
  }

  public async Task<ApiResult<List<FeedbackResponseModel>>> GetFeedbackTemplateForStudents(int organizationId, int userId)
  {
    try
    {
      var response = await http.GetAsync(api.GetBaseUrl + $"/feedback/{organizationId}/{userId}/students/get-feedback-for-submission");

      if (!response.IsSuccessStatusCode)
      {
        var message = await response.Content.ReadAsStringAsync();
        return ApiResult<List<FeedbackResponseModel>>.Error(message);
      }

      var data = await response.Content.ReadFromJsonAsync<ApiResult<List<FeedbackResponseModel>>>() ?? ApiResult<List<FeedbackResponseModel>>.Error("Empty Response from server");
      return data;

    }
    catch (HttpRequestException)
    {
      return ApiResult<List<FeedbackResponseModel>>.Error("Could not connect to the server. Please check your internet.");
    }
    catch (Exception)
    {
      return ApiResult<List<FeedbackResponseModel>>.Error("An unexpected error occurred");

    }
  }

  public async Task<ApiResult<List<SubmittedFeedbackResponseModel>>> GetSubmittedFeedback(int organizationId, string? sortByRating, string? category, string? sortBydate)
  {
    try
    {
      var baseUrl = api.GetBaseUrl + $"/feedback/{organizationId}/submissions";
      var queryParams = new Dictionary<string, string?>()
      {
        ["sortByRating"] = sortByRating,
        ["category"] = category,
        ["sortBydate"] = sortBydate
      };
      var filterParams = queryParams
        .Where(x => !string.IsNullOrWhiteSpace(x.Value))
        .ToDictionary(x => x.Key, x => x.Value);

      var url = QueryHelpers.AddQueryString(baseUrl, filterParams);

      var response = await http.GetAsync(url);

      if (!response.IsSuccessStatusCode)
      {
        var message = await response.Content.ReadAsStringAsync();
        return ApiResult<List<SubmittedFeedbackResponseModel>>.Error(message);
      }

      var data = await response.Content.ReadFromJsonAsync<ApiResult<List<SubmittedFeedbackResponseModel>>>() ?? ApiResult<List<SubmittedFeedbackResponseModel>>.Error("Empty Response from server");
      return data;

    }
    catch (HttpRequestException)
    {
      return ApiResult<List<SubmittedFeedbackResponseModel>>.Error("Could not connect to the server. Please check your internet.");
    }
    catch (Exception)
    {
      return ApiResult<List<SubmittedFeedbackResponseModel>>.Error("An unexpected error occurred");

    }
  }

  public async Task<ApiResult<bool>> SubmitFeedback(SubmitFeedbackRequest request)
  {
    try
    {
      var response = await http.PostAsJsonAsync(api.GetBaseUrl + $"/feedback/submit-feedback", request);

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