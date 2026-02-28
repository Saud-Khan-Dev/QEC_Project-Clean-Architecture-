using QecWebApp.UI.Models.Shared;
using QecWebApp.UI.Services.Abstraction;
using QecWebApp.UI.Services.Shared;

namespace QecWebApp.UI.Services.Implementation;

public class FacultyApi(HttpClient http, IBaseApi api) : IFacultyApi
{
    public async Task<ApiResult<List<AcademicPersonResponseModel>>> GetAllFacultiesByOrgId(int organization, int facultyId)
    {
        try
        {
            var response = await http.GetAsync(api.GetBaseUrl + "/faculty/{organizationId}/all-faculties");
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

    public async Task<ApiResult<AcademicPersonResponseModel>> GetFacultyById(int organizationId, int facultyId)
    {
        try
        {
            var response = await http.GetAsync(api.GetBaseUrl + $"/faculty/{organizationId}/{facultyId}");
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
}