using System.Text.Json;
using Qec.Contract.Organization.DTOs;
using QecWebApp.UI.Models.Organization;
using QecWebApp.UI.Services.Abstraction;
using QecWebApp.UI.Services.Shared;

namespace QecWebApp.UI.Services.Implementation;

public class OrganizationApi(HttpClient http, IBaseApi api) : IOrganizationApi
{
  public async Task<ApiResult<ResponseOrganizationModel>> CreateOrganization(CreateOrganizationRequest request)
  {
    try
    {
      var response = await http.PostAsJsonAsync(api.GetBaseUrl + "/organization/create-new-organization", request);
      if (!response.IsSuccessStatusCode)
      {
        var message = await response.Content.ReadAsStringAsync();
        return ApiResult<ResponseOrganizationModel>.Error(message);
      }

      var data = await response.Content.ReadFromJsonAsync<ApiResult<ResponseOrganizationModel>>() ?? ApiResult<ResponseOrganizationModel>.Error("Empty Response from server");
      return data;
    }
    catch (HttpRequestException)
    {
      return ApiResult<ResponseOrganizationModel>.Error("Could not connect to the server. Please check your internet.");
    }
    catch (Exception)
    {
      return ApiResult<ResponseOrganizationModel>.Error("An unexpected error occurred");
    }
  }

  public async Task<ApiResult<List<ResponseOrganizationModel>>> GetAllOrganizations()
  {
    try
    {
      var response = await http.GetAsync(api.GetBaseUrl + "/organization/all");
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

  public async Task<ApiResult<ResponseOrganizationModel>> GetOrganizationById(int organizationId)
  {
    try
    {
      var response = await http.GetAsync(api.GetBaseUrl + $"/organization/get-organization/{organizationId}");
      if (!response.IsSuccessStatusCode)
      {
        var message = await response.Content.ReadAsStringAsync();
        return ApiResult<ResponseOrganizationModel>.Error(message);
      }

      var data = await response.Content.ReadFromJsonAsync<ApiResult<ResponseOrganizationModel>>() ?? ApiResult<ResponseOrganizationModel>.Error("Empty Response from server");
      return data;
    }
    catch (HttpRequestException)
    {
      return ApiResult<ResponseOrganizationModel>.Error("Could not connect to the server. Please check your internet.");
    }
    catch (Exception)
    {
      return ApiResult<ResponseOrganizationModel>.Error("An unexpected error occurred");
    }
  }
}