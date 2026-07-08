using MediatR;
using Qec.Application.Common.Interface.Service.FileStorageService;
using Qec.Application.Common.Interface.Service.OcrService;
using Qec.Application.Common.Result;
using Qec.Domain.Entities.cs;
using Qec.Domain.Repository.IDocumentSubmittedRepository;
using Qec.Domain.Repository.IDocumentTemplateRepository;
using Qec.Domain.Repository.IOrganizationRepository;
using Qec.Domain.Repository.IUserRepository;

namespace Qec.Application.Document.Command.SubmitDocument;

public class SubmitDocumentCommandHandler(IUserRepository userRepository, IOrganizationRepository organizationRepository, IDocumentTemplateRepository documentTemplateRepository, IDocumentSubmittedRepository documentSubmittedRepository, IFileExtractionService fileExtractionService, IFileStorageService fileStorageService) : IRequestHandler<SubmitDocumentCommand, Result<bool>>
{
  public async Task<Result<bool>> Handle(SubmitDocumentCommand request, CancellationToken cancellationToken)
  {
    var organization = await organizationRepository.GetOrganizationById(request.OrganizationId);
    if (organization == null)
    {
      return Result<bool>.Error("NO Organization Found");
    }
    var user = await userRepository.GetUserByIdAsync(request.OrganizationId, request.UserId);
    if (user == null)
    {
      return Result<bool>.Error("NO User Found");
    }

    var isSubmitted = await documentSubmittedRepository.GetSubmittedDocument(organization.Id, request.Dto.DocumentTemplateId, request.UserId);

    if (isSubmitted != null)
    {
      return Result<bool>.Error("Already Uploaded");
    }
    var documentTemplate = await documentTemplateRepository.GetDocumentTemplate(organization.Id, request.Dto.DocumentTemplateId);
    if (documentTemplate == null)
    {
      return Result<bool>.Error("NO Document Template Found");
    }

    using var stream = new MemoryStream(request.Dto.FileBuffer);
    string scannedText = await fileExtractionService.ExtractTextAsync(stream, request.Dto.FileName);

    foreach (var word in request.Dto.UserKeywords.Values)
    {
      if (!string.IsNullOrWhiteSpace(word))
      {
        if (!scannedText.Contains(word, StringComparison.OrdinalIgnoreCase))
        {
          return Result<bool>.Error($"Verification Failed: '{word}' was not found in the document.");
        }
      }
    }

    var path = await fileStorageService.SaveFileAsync(request.Dto.FileBuffer, request.Dto.FileName, "Document");
    var submitDocument = new DocumentSubmitted(
      documentTemplate.Id,
      user.Id,
      path
    );
    documentTemplate.AddSubmission(submitDocument);
    await documentSubmittedRepository.SaveChangesInDocumentSubmitttedTable();
    return Result<bool>.Ok(true);

  }
}