using MediatR;
using Qec.Application.Common.Result;
using Qec.Application.Document.DTOs;

namespace Qec.Application.Document.Query.GetAllTemplates;

public class GetAllTemplatesQueryHandler : IRequestHandler<GetAllTemplatesQuery, Result<List<DocumentTemplateResponseDto>>>
{
  public Task<Result<List<DocumentTemplateResponseDto>>> Handle(GetAllTemplatesQuery request, CancellationToken cancellationToken)
  {
    throw new NotImplementedException();
  }
}