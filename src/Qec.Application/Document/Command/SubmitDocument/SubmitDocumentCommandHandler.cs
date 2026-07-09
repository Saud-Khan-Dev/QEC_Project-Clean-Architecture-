using MediatR;
using Qec.Application.Common.Interface.Service.FileStorageService;
using Qec.Application.Common.Result;
using Qec.Domain.Entities.cs;
using Qec.Domain.Repository.IDocumentSubmittedRepository;
using Qec.Domain.Repository.IDocumentTemplateRepository;

public class SubmitDocumentCommandHandler(IDocumentTemplateRepository documentTemplateRepository, IDocumentSubmittedRepository documentSubmittedRepository, IFileStorageService fileStorageService) : IRequestHandler<SubmitDocumentCommand, Result<bool>>
{
  public async Task<Result<bool>> Handle(SubmitDocumentCommand request, CancellationToken cancellationToken)
  {

    var documentTemplate = await documentTemplateRepository.GetDocumentTemplateWithKeywords(request.OrganizationId, request.Dto.DocumentTemplateId);
    if (documentTemplate == null)
    {
      return Result<bool>.Error("NO Document Template Found");
    }
    var path = await fileStorageService.SaveFileAsync(request.Dto.FileBuffer, request.Dto.FileName, "Document");
    var submitDocument = new DocumentSubmitted(
      documentTemplate.Id,
      request.UserId,
      path
    );
    documentTemplate.AddSubmission(submitDocument);
    await documentSubmittedRepository.SaveChangesInDocumentSubmitttedTable();
    return Result<bool>.Ok(true);

  }
}