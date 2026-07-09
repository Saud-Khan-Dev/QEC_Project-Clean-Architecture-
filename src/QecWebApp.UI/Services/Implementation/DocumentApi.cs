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
      var response = await http.GetAsync(api.GetBaseUrl + $"/document/all-document-templates"
      );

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

  public async Task<ApiResult<DocumentTemplateResponseModel>> GetDocumentTemplate(int documentTemplateId)
  {
    try
    {
      var response = await http.GetAsync(api.GetBaseUrl + $"/document/{documentTemplateId}"
      );

      if (!response.IsSuccessStatusCode)
      {
        var message = await response.Content.ReadAsStringAsync();
        return ApiResult<DocumentTemplateResponseModel>.Error(message);
      }
      var data = await response.Content.ReadFromJsonAsync<ApiResult<DocumentTemplateResponseModel>>() ?? ApiResult<DocumentTemplateResponseModel>.Error("Empty Response from server");
      return data;
    }
    catch (HttpRequestException)
    {
      return ApiResult<DocumentTemplateResponseModel>.Error("Could not connect to the server. Please check your internet.");
    }
    catch (Exception)
    {
      return ApiResult<DocumentTemplateResponseModel>.Error("An unexpected error occurred");

    }
  }

  public async Task<ApiResult<List<DocumentTemplateResponseModel>>> GetDocumentTemplateForSubmission()
  {
    try
    {
      var response = await http.GetAsync(api.GetBaseUrl + "/document/for-submission"
      );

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

  public async Task<ApiResult<List<RejectedDocumentResponseModel>>> GetRejectedDocuments()
  {
    try
    {
      var response = await http.GetAsync(api.GetBaseUrl + $"/document/rejected-documents"
      );

      if (!response.IsSuccessStatusCode)
      {
        var message = await response.Content.ReadAsStringAsync();
        return ApiResult<List<RejectedDocumentResponseModel>>.Error(message);
      }
      var data = await response.Content.ReadFromJsonAsync<ApiResult<List<RejectedDocumentResponseModel>>>() ?? ApiResult<List<RejectedDocumentResponseModel>>.Error("Empty Response from server");
      return data;
    }
    catch (HttpRequestException)
    {
      return ApiResult<List<RejectedDocumentResponseModel>>.Error("Could not connect to the server. Please check your internet.");
    }
    catch (Exception)
    {
      return ApiResult<List<RejectedDocumentResponseModel>>.Error("An unexpected error occurred");

    }
  }

  public async Task<ApiResult<SubmittedDocsForReviewModel>> GetSubmittedDocumentsForReview(int documentTemplateId)
  {
    try
    {
      var response = await http.GetAsync(api.GetBaseUrl + $"/document/{documentTemplateId}/submissions"
      );

      if (!response.IsSuccessStatusCode)
      {
        var message = await response.Content.ReadAsStringAsync();
        return ApiResult<SubmittedDocsForReviewModel>.Error(message);
      }
      var data = await response.Content.ReadFromJsonAsync<ApiResult<SubmittedDocsForReviewModel>>() ?? ApiResult<SubmittedDocsForReviewModel>.Error("Empty Response from server");
      return data;
    }
    catch (HttpRequestException)
    {
      return ApiResult<SubmittedDocsForReviewModel>.Error("Could not connect to the server. Please check your internet.");
    }
    catch (Exception)
    {
      return ApiResult<SubmittedDocsForReviewModel>.Error("An unexpected error occurred");

    }
  }

  public async Task<ApiResult<ExtractedKeywordsFromDocResponseModel>> CheckDocument(SubmitDocumentRequest request)
  {
    try
    {
      var response = await http.PostAsJsonAsync(api.GetBaseUrl + $"/document/check", request);
      if (!response.IsSuccessStatusCode)
      {
        var message = await response.Content.ReadAsStringAsync();
        return ApiResult<ExtractedKeywordsFromDocResponseModel>.Error(message);
      }
      var data = await response.Content.ReadFromJsonAsync<ApiResult<ExtractedKeywordsFromDocResponseModel>>() ?? ApiResult<ExtractedKeywordsFromDocResponseModel>.Error("Empty Response from server");
      return data;
    }
    catch (HttpRequestException)
    {
      return ApiResult<ExtractedKeywordsFromDocResponseModel>.Error("Could not connect to the server. Please check your internet.");
    }
    catch (Exception)
    {
      return ApiResult<ExtractedKeywordsFromDocResponseModel>.Error("An unexpected error occurred");

    }
  }

  public async Task<ApiResult<bool>> SubmitDocumentReview(SubmitReviewRequest request)
  {
    try
    {
      var response = await http.PostAsJsonAsync(api.GetBaseUrl + $"/document/submit-review", request);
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

  public async Task<ApiResult<bool>> UpdateDocumentTemplate(UpdateDocumentTemplateRequest request)
  {
    try
    {
      var response = await http.PutAsJsonAsync(api.GetBaseUrl + "/document/update-document-template", request);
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

  public async Task<ApiResult<bool>> SubmitDocument(SubmitDocumentRequest request)
  {
    try
    {
      var response = await http.PostAsJsonAsync(api.GetBaseUrl + $"/document/submit", request);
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