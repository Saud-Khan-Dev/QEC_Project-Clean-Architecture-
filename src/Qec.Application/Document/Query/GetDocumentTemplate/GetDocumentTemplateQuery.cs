using MediatR;
using Qec.Application.Common.Result;
using Qec.Application.Document.DTOs;

namespace Qec.Application.Document.Query.GetDocumentTemplate;

public record GetDocumentTemplateQuery(int OrganizationId, string Role) : IRequest<Result<List<DocumentTemplateResponseDto>>>;