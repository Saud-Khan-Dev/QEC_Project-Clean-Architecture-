using MapsterMapper;
using MediatR;
using Qec.Application.Common.Interface.ICurrentUser;
using Qec.Application.Common.Result;
using Qec.Application.Document.DTOs;
using Qec.Domain.Enums.Roles;
using Qec.Domain.Repository.IDocumentTemplateRepository;
using Qec.Domain.Repository.IOrganizationRepository;

namespace Qec.Application.Document.Query.GetAllDocumentTemplate;

public class GetAllDocumentTemplateQueryHandler(IOrganizationRepository organizationRepository, IDocumentTemplateRepository documentTemplateRepository, ICurrentUser currentUser, IMapper mapper) : IRequestHandler<GetAllDocumentTemplateQuery, Result<List<DocumentTemplateResponseDto>>>
{

    public async Task<Result<List<DocumentTemplateResponseDto>>> Handle(GetAllDocumentTemplateQuery request, CancellationToken cancellationToken)
    {
        var organization = await organizationRepository.GetOrganizationById(request.OrganizationId);

        if (organization == null)
        {
            return Result<List<DocumentTemplateResponseDto>>.Error("No Organization Found");
        }

        var roleString = currentUser.CurrentUserRole;

        var role = Enum.Parse<Role>(roleString);
        var dcumentTemplates = await documentTemplateRepository.GetAllDocumentTemplates(organization.Id, role);
        if (!dcumentTemplates.Any())
        {
            return Result<List<DocumentTemplateResponseDto>>.Error("No Documents Required yet");
        }
        var result = mapper.Map<List<DocumentTemplateResponseDto>>(dcumentTemplates);
        return Result<List<DocumentTemplateResponseDto>>.Ok(result);
    }
}