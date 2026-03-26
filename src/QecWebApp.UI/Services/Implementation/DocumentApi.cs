using Qec.Contract.Document.DTOs;
using QecWebApp.UI.Models.Document;
using QecWebApp.UI.Services.Abstraction;
using QecWebApp.UI.Services.Shared;

namespace QecWebApp.UI.Services.Implementation;

public class DocumentApi(HttpClient http, IBaseApi api) : IDocumentApi
{
  public async Task<ApiResult<bool>> CreateDocumentTemplate(CreateDocumentTemplateRequest request)
  {
    try
    {
      var response = await http.PostAsJsonAsync(api.GetBaseUrl + "/document/create-document-template", request);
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

  public async Task<ApiResult<List<DocumentTemplateResponseModel>>> GetAllTheDocumentTemplates()
  {
    try
    {
      var response = await http.GetAsync(api.GetBaseUrl + "/document/for-submission");
      if (!response.IsSuccessStatusCode)
      {
        var message = await response.Content.ReadAsStringAsync();
        return ApiResult<List<DocumentTemplateResponseModel>>.Error(message);
      }
      var data = await response.Content.ReadFromJsonAsync<ApiResult<List<DocumentTemplateResponseModel>>>() ?? ApiResult<List<DocumentTemplateResponseModel>>.Error("Empty Response from server");
      return data;
    }
    catch (HttpRequestException)
    {
      return ApiResult<List<DocumentTemplateResponseModel>>.Error("Could not connect to the server. Please check your internet.");
    }
    catch (Exception)
    {
      return ApiResult<List<DocumentTemplateResponseModel>>.Error("An unexpected error occurred");

    }
  }
}