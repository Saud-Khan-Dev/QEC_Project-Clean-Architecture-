using Qec.Contract.ClassRequest.DTOs;
using QecWebApp.UI.Models.EnrolledClass;
using QecWebApp.UI.Models.Student;
using QecWebApp.UI.Models.ClassRequestModel;
using QecWebApp.UI.Services.Abstraction;
using QecWebApp.UI.Services.Shared;

namespace QecWebApp.UI.Services.Implementation;

public class StudentApi(HttpClient http, IBaseApi api) : IStudentApi
{
    public async Task<ApiResult<StudentInformationModel>> GetStudentById()
    {
        try
        {
            var response = await http.GetAsync(api.GetBaseUrl + "/student");
            if (!response.IsSuccessStatusCode)
            {
                var message = await response.Content.ReadAsStringAsync();
                return ApiResult<StudentInformationModel>.Error(message);
            }
            var data = await response.Content.ReadFromJsonAsync<ApiResult<StudentInformationModel>>() ?? ApiResult<StudentInformationModel>.Error("Empty Response from server");
            return data;
        }
        catch (HttpRequestException)
        {
            return ApiResult<StudentInformationModel>.Error("Could not connect to the server. Please check your internet.");
        }
        catch (Exception)
        {
            return ApiResult<StudentInformationModel>.Error("An unexpected error occurred");
        }
    }

    public async Task<ApiResult<RequestForClassModel>> MakeARequestForClass(RequestForClassRequest request)
    {
        try
        {
            var response = await http.PostAsJsonAsync(api.GetBaseUrl + "/student/make-request-for-class", request);
            if (!response.IsSuccessStatusCode)
            {
                var message = await response.Content.ReadAsStringAsync();
                return ApiResult<RequestForClassModel>.Error(message);
            }
            var data = await response.Content.ReadFromJsonAsync<ApiResult<RequestForClassModel>>() ?? ApiResult<RequestForClassModel>.Error("Empty Response from server");
            return data;
        }
        catch (HttpRequestException)
        {
            return ApiResult<RequestForClassModel>.Error("Could not connect to the server. Please check your internet.");
        }
        catch (Exception)
        {
            return ApiResult<RequestForClassModel>.Error("An unexpected error occurred");
        }
    }

    public async Task<ApiResult<List<EnrolledClassModel>>> StudentEnrolledIn()
    {
        try
        {
            var response = await http.GetAsync(api.GetBaseUrl + $"/student/enrolled-in-classes");
            if (!response.IsSuccessStatusCode)
            {
                var message = await response.Content.ReadAsStringAsync();
                return ApiResult<List<EnrolledClassModel>>.Error(message);
            }
            var data = await response.Content.ReadFromJsonAsync<ApiResult<List<EnrolledClassModel>>>() ?? ApiResult<List<EnrolledClassModel>>.Error("Empty Response from server");
            return data;
        }
        catch (HttpRequestException)
        {
            return ApiResult<List<EnrolledClassModel>>.Error("Could not connect to the server. Please check your internet.");
        }
        catch (Exception)
        {
            return ApiResult<List<EnrolledClassModel>>.Error("An unexpected error occurred");
        }
    }

  public async Task<ApiResult<bool>> UpdateProfile(UpdateUserDataRequest request)
  {
        try
        {

            var response = await http.PutAsJsonAsync(api.GetBaseUrl + $"/student/update-profile", request);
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