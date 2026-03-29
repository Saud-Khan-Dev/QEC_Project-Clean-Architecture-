using MediatR;
using Qec.Application.Common.Result;
using Qec.Application.Document.DTOs;

namespace Qec.Application.Document.Query.GetSingleDocumentTemplateById;

public record GetSingleDocumentTemplateByIdQuery(int OrganizationId, int DocumentTemplateId) : IRequest<Result<DocumentTemplateResponseDto>>;