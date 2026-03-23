using MediatR;
using Qec.Application.Common.Result;
using Qec.Application.Document.DTOs;

namespace Qec.Application.Document.Query.GetAllTemplates;

public record GetAllTemplatesQuery(int OrganizationId) : IRequest<Result<List<DocumentTemplateResponseDto>>>;