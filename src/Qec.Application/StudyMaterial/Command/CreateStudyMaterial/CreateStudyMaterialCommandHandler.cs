using MediatR;
using Qec.Application.Common.Result;
using Qec.Domain.Repository.IClassRepository;
using Qec.Domain.Repository.IOrganizationRepository;

namespace Qec.Application.StudyMaterial.Command.CreateStudyMaterial;

public class CreateStudyMaterialCommandHandler(IOrganizationRepository organizationRepository, IClassRepository classRepository) : IRequestHandler<CreateStudyMaterialCommand, Result<bool>>
{
    public async Task<Result<bool>> Handle(CreateStudyMaterialCommand request, CancellationToken cancellationToken)
    {
        var organization = await organizationRepository.GetOrganizationById(request.OrganizationId);

        if (organization == null)
        {
            return Result<bool>.Error("No Organization Found");
        }
        var classEntity = await classRepository.GetClassById(organization.Id, request.Dto.ClassId);
        if (classEntity == null)
        {
            return Result<bool>.Error("No Class Found");
        }
        var studyMaterial = new Domain.Entities.cs.StudyMaterial(request.Dto.TopicName, request.Dto.MaterialLink, request.Dto.Description);
        classEntity.StudyMaterials.Add(studyMaterial);
        await classRepository.SaveChangesInClassTable();
        return Result<bool>.Ok(true);

    }
}