using Qec.Contract.Document.DTOs;
using QecWebApp.UI.Services.Shared;

namespace QecWebApp.UI.Services.Abstraction;

public interface IDocumentApi
{
    Task<ApiResult<bool>> CreateDocumentTemplate(CreateDocumentTemplateRequest request);
}