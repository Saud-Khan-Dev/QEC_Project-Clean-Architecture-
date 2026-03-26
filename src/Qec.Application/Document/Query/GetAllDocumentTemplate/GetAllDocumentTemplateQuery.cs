using MediatR;
using Qec.Application.Common.Result;
using Qec.Application.Document.DTOs;

namespace Qec.Application.Document.Query.GetAllDocumentTemplate;

public record GetAllDocumentTemplateQuery(int OrganizationId) : IRequest<Result<List<DocumentTemplateResponseDto>>>;