using MediatR;
using Qec.Application.Common.Result;
using Qec.Application.Document.DTOs;

namespace Qec.Application.Document.Query.GetAllDocumentTemplateForSubmission;

public class GetAllDocumentTemplateForSubmissionQueryHandler : IRequestHandler<GetAllDocumentTemplateForSubmissionQuery, Result<List<DocumentTemplateResponseDto>>>
{

  public Task<Result<List<DocumentTemplateResponseDto>>> Handle(GetAllDocumentTemplateForSubmissionQuery request, CancellationToken cancellationToken)
  {
    throw new NotImplementedException();
  }
}