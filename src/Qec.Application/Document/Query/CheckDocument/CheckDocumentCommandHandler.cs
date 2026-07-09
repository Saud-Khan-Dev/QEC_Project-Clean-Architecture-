using MediatR;
using Qec.Application.Common.Interface.Service.FileStorageService;
using Qec.Application.Common.Result;
using Qec.Domain.Entities.cs;
using Qec.Domain.Repository.IDocumentSubmittedRepository;
using Qec.Domain.Repository.IDocumentTemplateRepository;
using Qec.Domain.Repository.IOrganizationRepository;
using Qec.Domain.Repository.IUserRepository;

namespace Qec.Application.Document.Command.SubmitDocument;

public class CheckDocumentCommandHandler(IUserRepository userRepository, IOrganizationRepository organizationRepository, IDocumentTemplateRepository documentTemplateRepository, IDocumentSubmittedRepository documentSubmittedRepository, IFileExtractionService fileExtractionService, IKeywordExtractionAI keywordExtractionAI) : IRequestHandler<CheckDocumentCommand, Result<ExtractedKeywordsFromDocResponseDto>>
{
  public async Task<Result<ExtractedKeywordsFromDocResponseDto>> Handle(CheckDocumentCommand request, CancellationToken cancellationToken)
  {
    var organization = await organizationRepository.GetOrganizationById(request.OrganizationId);
    if (organization == null)
    {
      return Result<ExtractedKeywordsFromDocResponseDto>.Error("NO Organization Found");
    }
    var user = await userRepository.GetUserByIdAsync(request.OrganizationId, request.UserId);
    if (user == null)
    {
      return Result<ExtractedKeywordsFromDocResponseDto>.Error("NO User Found");
    }

    var isSubmitted = await documentSubmittedRepository.GetSubmittedDocument(organization.Id, request.Dto.DocumentTemplateId, request.UserId);

    if (isSubmitted != null)
    {
      return Result<ExtractedKeywordsFromDocResponseDto>.Error("Already Uploaded");
    }
    var documentTemplate = await documentTemplateRepository.GetDocumentTemplateWithKeywords(organization.Id, request.Dto.DocumentTemplateId);
    if (documentTemplate == null)
    {
      return Result<ExtractedKeywordsFromDocResponseDto>.Error("NO Document Template Found");
    }

    using var stream = new MemoryStream(request.Dto.FileBuffer);
    string scannedText = await fileExtractionService.ExtractTextAsync(stream, request.Dto.FileName);


    var keywords = documentTemplate.Keywords.Select(k => k.Keyword).ToList();

    var res = await keywordExtractionAI.ExtractKeywords(scannedText, keywords);

    for (int i = 0; i < res.Count; i++)
    {
      if (res[keywords[i]] == "")
      {
        return Result<ExtractedKeywordsFromDocResponseDto>.Error($"This Field {keywords[i]} is not found in your Document");
      }
    }


    if (res == null)
    {
      return Result<ExtractedKeywordsFromDocResponseDto>.Error("Does not have required Data");
    }

    return Result<ExtractedKeywordsFromDocResponseDto>.Ok(new ExtractedKeywordsFromDocResponseDto(documentTemplate.Id, res));

  }
}