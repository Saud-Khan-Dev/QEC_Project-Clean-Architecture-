
using Qec.Contract.Address.DTOs;
using QecWebApp.UI.Models.Address;
using QecWebApp.UI.Services.Abstraction;
using QecWebApp.UI.Services.Shared;

namespace QecWebApp.UI.Services.Implementation;

public class AddressApi(HttpClient http, IBaseApi api) : IAddressApi
{
  public async Task<ApiResult<bool>> AddAddress(AddressRequest request)
  {
    try
    {
      var response = await http.PostAsJsonAsync(api.GetBaseUrl + "/address/add-address", request);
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

  public async Task<ApiResult<AddressResponseModel>> GetAddress(int organizationId)
  {
    try
    {
      var response = await http.GetAsync(api.GetBaseUrl + $"/address/{organizationId}");
      if (!response.IsSuccessStatusCode)
      {
        var message = await response.Content.ReadAsStringAsync();
        return ApiResult<AddressResponseModel>.Error(message);
      }
      var data = await response.Content.ReadFromJsonAsync<ApiResult<AddressResponseModel>>() ?? ApiResult<AddressResponseModel>.Error("Empty Response from server");
      return data;

    }
    catch (HttpRequestException)
    {
      return ApiResult<AddressResponseModel>.Error("Could not connect to the server. Please check your internet.");
    }
    catch (Exception)
    {
      return ApiResult<AddressResponseModel>.Error("An unexpected error occurred");
    }
  }


  public async Task<ApiResult<bool>> UpdateAddress(UpdateAddressRequest request)
  {
    try
    {
      var response = await http.PutAsJsonAsync(api.GetBaseUrl + "/address/update-address", request);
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