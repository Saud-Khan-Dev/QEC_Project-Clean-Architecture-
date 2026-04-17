
using System.Text.Json;
using Qec.Contract.ClassRequest.DTOs;
using Qec.Contract.User.DTOs;
using QecWebApp.UI.Models.ClassRequestModel;
using QecWebApp.UI.Models.Course;
using QecWebApp.UI.Models.EnrolledClass;
using QecWebApp.UI.Models.Staff;
using QecWebApp.UI.Services.Abstraction;
using QecWebApp.UI.Services.Shared;

namespace QecWebApp.UI.Services.Implementation;

public class FacultyApi(HttpClient http, IBaseApi api) : IFacultyApi
{
    public async Task<ApiResult<bool>> AcceptRequestForClass(AcceptClassRequest request)
    {

        try
        {
            var response = await http.PostAsJsonAsync(api.GetBaseUrl + "/faculty/accpet-request", request);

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

    public async Task<ApiResult<bool>> AssignCourseToClass(AssignCourseToClassRequest request)
    {
        try
        {

            var response = await http.PostAsJsonAsync(api.GetBaseUrl + "/faculty/assign-course-to-class", request);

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

    public async Task<ApiResult<bool>> DeleteAssignedCourse(int assignmentId)
    {
        try
        {

            var response = await http.DeleteAsync(api.GetBaseUrl + $"/faculty/{assignmentId}/remove-assigned-course-to-class");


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


    public async Task<ApiResult<List<AcademicPersonResponseModel>>> GetAllFacultiesByOrgId()
    {
        try
        {
            var response = await http.GetAsync(api.GetBaseUrl + $"/faculty/all-faculties");
            if (!response.IsSuccessStatusCode)
            {
                var message = await response.Content.ReadAsStringAsync();
                return ApiResult<List<AcademicPersonResponseModel>>.Error(message);
            }
            var data = await response.Content.ReadFromJsonAsync<ApiResult<List<AcademicPersonResponseModel>>>() ?? ApiResult<List<AcademicPersonResponseModel>>.Error("Empty Response from server");
            return data;
        }
        catch (HttpRequestException)
        {
            return ApiResult<List<AcademicPersonResponseModel>>.Error("Could not connect to the server. Please check your internet.");
        }
        catch (Exception)
        {
            return ApiResult<List<AcademicPersonResponseModel>>.Error("An unexpected error occurred");
        }
    }

    public async Task<ApiResult<List<AllRequestsForClassResponseModel>>> GetAllRequestForClass(int classId)
    {
        try
        {

            var response = await http.GetAsync(api.GetBaseUrl + $"/faculty/get-all-request/{classId}");
            if (!response.IsSuccessStatusCode)
            {
                var message = await response.Content.ReadAsStringAsync();
                return ApiResult<List<AllRequestsForClassResponseModel>>.Error(message);
            }
            var data = await response.Content.ReadFromJsonAsync<ApiResult<List<AllRequestsForClassResponseModel>>>() ?? ApiResult<List<AllRequestsForClassResponseModel>>.Error("Empty Response from server");
            return data;
        }
        catch (HttpRequestException)
        {
            return ApiResult<List<AllRequestsForClassResponseModel>>.Error("Could not connect to the server. Please check your internet.");
        }
        catch (Exception)
        {
            return ApiResult<List<AllRequestsForClassResponseModel>>.Error("An unexpected error occurred");
        }
    }

    public async Task<ApiResult<List<AssignedCourseToClassModel>>> GetAssignedCoursesToClass(int facultyId)
    {

        try
        {
            var response = await http.GetAsync(api.GetBaseUrl + $"/faculty/{facultyId}/assigned-courses-to-class");
            if (!response.IsSuccessStatusCode)
            {
                var message = await response.Content.ReadAsStringAsync();
                return ApiResult<List<AssignedCourseToClassModel>>.Error(message);
            }
            var data = await response.Content.ReadFromJsonAsync<ApiResult<List<AssignedCourseToClassModel>>>() ?? ApiResult<List<AssignedCourseToClassModel>>.Error("Empty Response from server");
            return data;
        }
        catch (HttpRequestException)
        {
            return ApiResult<List<AssignedCourseToClassModel>>.Error("Could not connect to the server. Please check your internet.");
        }
        catch (Exception)
        {
            return ApiResult<List<AssignedCourseToClassModel>>.Error("An unexpected error occurred");
        }
    }

    public async Task<ApiResult<List<EnrolledStudentModel>>> GetEnrolledStudentInClass(int classId)
    {
        try
        {
            var response = await http.GetAsync(api.GetBaseUrl + $"/faculty/{classId}/enrolled-students");
            if (!response.IsSuccessStatusCode)
            {
                var message = await response.Content.ReadAsStringAsync();
                return ApiResult<List<EnrolledStudentModel>>.Error(message);
            }
            var data = await response.Content.ReadFromJsonAsync<ApiResult<List<EnrolledStudentModel>>>() ?? ApiResult<List<EnrolledStudentModel>>.Error("Empty Response from server");
            return data;
        }
        catch (HttpRequestException)
        {
            return ApiResult<List<EnrolledStudentModel>>.Error("Could not connect to the server. Please check your internet.");
        }
        catch (Exception)
        {
            return ApiResult<List<EnrolledStudentModel>>.Error("An unexpected error occurred");
        }
    }

    public async Task<ApiResult<AcademicPersonResponseModel>> GetFacultyById()
    {
        try
        {
            var response = await http.GetAsync(api.GetBaseUrl + $"/faculty");
            if (!response.IsSuccessStatusCode)
            {
                var message = await response.Content.ReadAsStringAsync();
                return ApiResult<AcademicPersonResponseModel>.Error(message);
            }
            var data = await response.Content.ReadFromJsonAsync<ApiResult<AcademicPersonResponseModel>>() ?? ApiResult<AcademicPersonResponseModel>.Error("Empty Response from server");
            return data;
        }
        catch (HttpRequestException)
        {
            return ApiResult<AcademicPersonResponseModel>.Error("Could not connect to the server. Please check your internet.");
        }
        catch (Exception)
        {
            return ApiResult<AcademicPersonResponseModel>.Error("An unexpected error occurred");
        }
    }

    public async Task<ApiResult<bool>> RejectRequestForClass(int reqId)
    {
        try
        {

            var response = await http.DeleteAsync(api.GetBaseUrl + $"/faculty/reject-request/{reqId}");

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

    public async Task<ApiResult<bool>> UpdateProfile(UpdateUserDataRequest request)
    {
        try
        {

            var response = await http.PutAsJsonAsync(api.GetBaseUrl + $"/faculty/update-profile", request);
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