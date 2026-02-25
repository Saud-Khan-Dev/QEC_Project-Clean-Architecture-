using Qec.Contract.Organization.DTOs;
using QecWebApp.UI.Models.Organization;
using QecWebApp.UI.Services.Abstraction;
using QecWebApp.UI.Services.Shared;

namespace QecWebApp.UI.Services.Implementation;

public class Organization(HttpClient http, IBaseApi api) : IOrganization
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
      return ApiResult<ResponseOrganizationModel>.Ok(data.Value);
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