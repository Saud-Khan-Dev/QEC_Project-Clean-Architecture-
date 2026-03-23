using MediatR;
using Qec.Application.Common.Result;
using Qec.Application.Document.DTOs;

namespace Qec.Application.Document.Query.GetAllDocumentTemplateForSubmission;

public record GetAllDocumentTemplateForSubmissionQuery(int OrganizationId) : IRequest<Result<List<DocumentTemplateResponseDto>>>;