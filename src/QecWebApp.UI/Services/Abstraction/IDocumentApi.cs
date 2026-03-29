using Qec.Contract.Document.DTOs;
using QecWebApp.UI.Models.Document;
using QecWebApp.UI.Services.Shared;

namespace QecWebApp.UI.Services.Abstraction;

public interface IDocumentApi
{
    Task<ApiResult<bool>> CreateDocumentTemplate(CreateDocumentTemplateRequest request);
    Task<ApiResult<bool>> UpdateDocumentTemplate(UpdateDocumentTemplateRequest request);
    Task<ApiResult<DocumentTemplateResponseModel>> GetDocumentTemplate(int organizationId, int documentTemplateId);

    Task<ApiResult<bool>> SubmitDocument(int organizationId, int userId, SubmitDocumentRequest request);
    Task<ApiResult<bool>> SubmitDocumentReview(SubmitReviewRequest request);
    Task<ApiResult<List<DocumentTemplateResponseModel>>> GetAllTheDocumentTemplates(int organizationId);
    Task<ApiResult<DocumentTemplateResponseModel>> GetDocumentTemplateForSubmission();
    Task<ApiResult<SubmittedDocsForReviewModel>> GetSubmittedDocumentsForReview(int organizationId, int documentTemplateId);


}