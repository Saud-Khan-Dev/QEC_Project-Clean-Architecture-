using MediatR;
using Qec.Application.Common.Result;
using Qec.Domain.Entities.cs;
using Qec.Domain.Repository.IDocumentTemplateRepository;
using Qec.Domain.Repository.IOrganizationRepository;
using Qec.Domain.Repository.IUserRepository;

namespace Qec.Application.Document.Command.CreateDocumentTemplate;

public class CreateDocumentTemplateCommandHandler(IUserRepository userRepository, IOrganizationRepository organizationRepository, IDocumentTemplateRepository documentTemplateRepository) : IRequestHandler<CreateDocumentTemplateCommand, Result<bool>>
{
  public async Task<Result<bool>> Handle(CreateDocumentTemplateCommand request, CancellationToken cancellationToken)
  {
    var organization = await organizationRepository.GetOrganizationById(request.Dto.OrganizationId);
    if (organization == null)
    {
      return Result<bool>.Error("No Organization Found");
    }

    var user = await userRepository.GetAdminByIdAsync(organization.Id, request.Dto.CreatedByUserId);

    if (user == null || user.Admin == null)
    {
      return Result<bool>.Error("No User Found");
    }


    var documentTemplate = new DocumentTemplate(organization.Id, request.Dto.DocumentTitle, request.Dto.Description, request.Dto.StartingDateTime, request.Dto.EndingDateTime, user.Admin.Id, request.Dto.Role
);

    await documentTemplateRepository.CreateDocumentTemplate(documentTemplate);


    var keywords = request.Dto.Keywords.Select(k =>
      new DocumentTemplateKeyword(
        k.Keyword
      )
    ).ToList();

    documentTemplate.AddKeywords(keywords);
    await documentTemplateRepository.SaveChangesInDocumentTable();
    return Result<bool>.Ok(true);

  }
}