using Qec.Contract.Document.DTOs;
using QecWebApp.UI.Models.Document;
using QecWebApp.UI.Services.Shared;

namespace QecWebApp.UI.Services.Abstraction;

public interface IDocumentApi
{
    Task<ApiResult<bool>> CreateDocumentTemplate(CreateDocumentTemplateRequest request);
    Task<ApiResult<bool>> UpdateDocumentTemplate(UpdateDocumentTemplateRequest request);
    Task<ApiResult<DocumentTemplateResponseModel>> GetDocumentTemplate(int documentTemplateId);
    Task<ApiResult<ExtractedKeywordsFromDocResponseModel>> CheckDocument(SubmitDocumentRequest request);
    Task<ApiResult<bool>> SubmitDocument(SubmitDocumentRequest request);
    Task<ApiResult<bool>> SubmitDocumentReview(SubmitReviewRequest request);
    Task<ApiResult<List<DocumentTemplateResponseModel>>> GetAllTheDocumentTemplates();
    Task<ApiResult<List<DocumentTemplateResponseModel>>> GetDocumentTemplateForSubmission();
    Task<ApiResult<SubmittedDocsForReviewModel>> GetSubmittedDocumentsForReview(int documentTemplateId);
    Task<ApiResult<List<RejectedDocumentResponseModel>>> GetRejectedDocuments();

}