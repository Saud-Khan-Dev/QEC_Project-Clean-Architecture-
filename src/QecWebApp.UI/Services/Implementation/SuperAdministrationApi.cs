using QecWebApp.UI.Models.Organization;
using QecWebApp.UI.Services.Abstraction;
using QecWebApp.UI.Services.Shared;

public class SuperAdministrationApi(HttpClient http, IBaseApi api) : ISuperAdministrationApi
{

  public async Task<ApiResult<List<ResponseOrganizationModel>>> GetAllOrganizations()
  {
    try
    {
      var response = await http.GetAsync(api.GetBaseUrl + "/superAdmin/organizations");
      if (!response.IsSuccessStatusCode)
      {
        var message = await response.Content.ReadAsStringAsync();
        return ApiResult<List<ResponseOrganizationModel>>.Error(message);
      }
      var data = await response.Content.ReadFromJsonAsync<ApiResult<List<ResponseOrganizationModel>>>() ?? ApiResult<List<ResponseOrganizationModel>>.Error("Empty Response from server");
      return data;
    }
    catch (HttpRequestException)
    {
      return ApiResult<List<ResponseOrganizationModel>>.Error("Could not connect to the server. Please check your internet.");
    }
    catch (Exception)
    {
      return ApiResult<List<ResponseOrganizationModel>>.Error("An unexpected error occurred");
    }
  }


  public async Task<ApiResult<bool>> RemoveOrganization(int OrganizationId)
  {
    try
    {
      var response = await http.DeleteAsync(api.GetBaseUrl + $"/superAdmin/{OrganizationId}");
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