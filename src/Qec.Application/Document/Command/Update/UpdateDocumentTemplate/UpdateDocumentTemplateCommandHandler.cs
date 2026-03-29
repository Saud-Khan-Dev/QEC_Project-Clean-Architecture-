using MediatR;
using Qec.Application.Common.Result;
using Qec.Domain.Entities.cs;
using Qec.Domain.Repository.IDocumentTemplateRepository;
using Qec.Domain.Repository.IOrganizationRepository;

namespace Qec.Application.Document.Command.Update.UpdateDocumentTemplate;

public class UpdateDocumentTemplateCommandHandler(IOrganizationRepository organizationRepository, IDocumentTemplateRepository documentTemplateRepository) : IRequestHandler<UpdateDocumentTemplateCommand, Result<bool>>
{
  public async Task<Result<bool>> Handle(UpdateDocumentTemplateCommand request, CancellationToken cancellationToken)
  {
    var organization = await organizationRepository.GetOrganizationById(request.Dto.OrganizationId);
    if (organization == null)
    {
      return Result<bool>.Error("No Organization Found");
    }

    var documentTemplate = await documentTemplateRepository.GetDocumentTemplateWithKeywords(organization.Id, request.Dto.DocumentTemplateId);
    if (documentTemplate == null)
    {
      return Result<bool>.Error("No Document Template Found");
    }

    var keywords = request.Dto.Keywords.Select(k => new DocumentTemplateKeyword(
      k.Keyword
      )
    {
      Id = k.Id
    }).ToList();

    documentTemplate.UpdateDocumentTemplate(
      request.Dto.DocumentTitle,
      request.Dto.Description,
      request.Dto.StartingDateTime,
      request.Dto.EndingDateTime,
      request.Dto.Role
      );

    documentTemplate.UpdateKeywords(keywords);

    await documentTemplateRepository.SaveChangesInDocumentTable();
    return Result<bool>.Ok(true);
  }
}