using System.Text.Json;
using Qec.Contract.Assessment.DTOs;
using QecWebApp.UI.Models.AssessmentModel;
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

  public async Task<ApiResult<bool>> CreateOnlineAssessmentMcqs(CreateOnlineAssessmentMcqRequest request)
  {
    try
    {
      var response = await http.PostAsJsonAsync(api.GetBaseUrl + "/assessment/create-online-assessment", request);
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

  public async Task<ApiResult<List<McqModel>>> GenerateMcqsWithAi(CreateMcqsWithAiRequest request)
  {
    try
    {
      var response = await http.PostAsJsonAsync(api.GetBaseUrl + "/assessment/create-mcqs-ai", request);
      if (!response.IsSuccessStatusCode)
      {
        var message = await response.Content.ReadAsStringAsync();
        return ApiResult<List<McqModel>>.Error(message);
      }

      var data = await response.Content.ReadFromJsonAsync<ApiResult<List<McqModel>>>() ?? ApiResult<List<McqModel>>.Error("Empty Response from server");
      return data;

    }
    catch (HttpRequestException)
    {
      return ApiResult<List<McqModel>>.Error("Could not connect to the server. Please check your internet.");
    }
    catch (Exception)
    {
      return ApiResult<List<McqModel>>.Error("An unexpected error occurred");
    }
  }

  public async Task<ApiResult<List<AssessmentResponseModel>>> GetAllAssessmentsByClassId(int classId)
  {
    try
    {
      var response = await http.GetAsync(api.GetBaseUrl + $"/assessment/{classId}/all-assessments");
      if (!response.IsSuccessStatusCode)
      {
        var message = await response.Content.ReadAsStringAsync();
        return ApiResult<List<AssessmentResponseModel>>.Error(message);
      }

      var data = await response.Content.ReadFromJsonAsync<ApiResult<List<AssessmentResponseModel>>>() ?? ApiResult<List<AssessmentResponseModel>>.Error("Empty Response from server");
      return data;
    }
    catch (HttpRequestException)
    {
      return ApiResult<List<AssessmentResponseModel>>.Error("Could not connect to the server. Please check your internet.");
    }
    catch (Exception)
    {
      return ApiResult<List<AssessmentResponseModel>>.Error("An unexpected error occurred");
    }
  }

  public async Task<ApiResult<List<AssignmentResponseModel>>> GetAllAssignmentsByClassId(int classId)
  {
    try
    {
      var response = await http.GetAsync(api.GetBaseUrl + $"/assessment/assignments/{classId}");
      if (!response.IsSuccessStatusCode)
      {
        var message = await response.Content.ReadAsStringAsync();
        return ApiResult<List<AssignmentResponseModel>>.Error(message);
      }

      var data = await response.Content.ReadFromJsonAsync<ApiResult<List<AssignmentResponseModel>>>() ?? ApiResult<List<AssignmentResponseModel>>.Error("Empty Response from server");
      return data;
    }
    catch (HttpRequestException)
    {
      return ApiResult<List<AssignmentResponseModel>>.Error("Could not connect to the server. Please check your internet.");
    }
    catch (Exception)
    {
      return ApiResult<List<AssignmentResponseModel>>.Error("An unexpected error occurred");
    }
  }

  public async Task<ApiResult<McqAssessmentResponseModel>> GetAssessmentMcqs(int assessmentId)
  {
    try
    {

      var response = await http.GetAsync(api.GetBaseUrl + $"/assessment/{assessmentId}/mcqs");
      if (!response.IsSuccessStatusCode)
      {
        var message = await response.Content.ReadAsStringAsync();
        return ApiResult<McqAssessmentResponseModel>.Error(message);
      }

      var data = await response.Content.ReadFromJsonAsync<ApiResult<McqAssessmentResponseModel>>() ?? ApiResult<McqAssessmentResponseModel>.Error("Empty Response from server");
      return data;
    }
    catch (HttpRequestException)
    {
      return ApiResult<McqAssessmentResponseModel>.Error("Could not connect to the server. Please check your internet.");
    }
    catch (Exception)
    {
      return ApiResult<McqAssessmentResponseModel>.Error("An unexpected error occurred");
    }
  }

  public async Task<ApiResult<List<GetStudentMarksModel>>> GetStudentMarks(int studentId, int classId)
  {
    try
    {
      var response = await http.GetAsync(api.GetBaseUrl + $"/assessment/class/{classId}/get-marks/{studentId}");
      if (!response.IsSuccessStatusCode)
      {
        var message = await response.Content.ReadAsStringAsync();
        return ApiResult<List<GetStudentMarksModel>>.Error(message);
      }

      var data = await response.Content.ReadFromJsonAsync<ApiResult<List<GetStudentMarksModel>>>() ?? ApiResult<List<GetStudentMarksModel>>.Error("Empty Response from server");
      return data;
    }
    catch (HttpRequestException)
    {
      return ApiResult<List<GetStudentMarksModel>>.Error("Could not connect to the server. Please check your internet.");
    }
    catch (Exception)
    {
      return ApiResult<List<GetStudentMarksModel>>.Error("An unexpected error occurred");
    }
  }

  public async Task<ApiResult<List<SubmittedAssignmentsResponseModel>>> GetSubmittedAssignmets(int classId)
  {
    try
    {
      var response = await http.GetAsync(api.GetBaseUrl + $"/assessment/assignment/submissions/{classId}");
      if (!response.IsSuccessStatusCode)
      {
        var message = await response.Content.ReadAsStringAsync();
        return ApiResult<List<SubmittedAssignmentsResponseModel>>.Error(message);
      }

      var data = await response.Content.ReadFromJsonAsync<ApiResult<List<SubmittedAssignmentsResponseModel>>>() ?? ApiResult<List<SubmittedAssignmentsResponseModel>>.Error("Empty Response from server");
      return data;
    }
    catch (HttpRequestException)
    {
      return ApiResult<List<SubmittedAssignmentsResponseModel>>.Error("Could not connect to the server. Please check your internet.");
    }
    catch (Exception)
    {
      return ApiResult<List<SubmittedAssignmentsResponseModel>>.Error("An unexpected error occurred");
    }
  }

  public async Task<ApiResult<bool>> SubmitAssignment(SubmitAssignmentRequest request)
  {
    try
    {

      var response = await http.PostAsJsonAsync(api.GetBaseUrl + "/assessment/assignment/submit", request);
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

  public async Task<ApiResult<bool>> SubmitMcqs(McqSubmissionRequest request)
  {
    try
    {

      var response = await http.PostAsJsonAsync(api.GetBaseUrl + "/assessment/mcqs/submit", request);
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

  public async Task<ApiResult<bool>> UploadMarks(UploadMarksRequest request)
  {
    try
    {
      var response = await http.PostAsJsonAsync(api.GetBaseUrl + "/assessment/upload-marks", request);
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