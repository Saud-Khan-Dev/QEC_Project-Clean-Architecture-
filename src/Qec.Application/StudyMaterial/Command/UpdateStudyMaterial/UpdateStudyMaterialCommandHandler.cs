using MediatR;
using Qec.Application.Common.Result;
using Qec.Domain.Repository.IClassRepository;
using Qec.Domain.Repository.IOrganizationRepository;
using Qec.Domain.Repository.IStudyMaterialRepository;

namespace Qec.Application.StudyMaterial.Command.UpdateStudyMaterial;

public class UpdateStudyMaterialCommandHandler(IOrganizationRepository organizationRepository, IClassRepository classRepository, IStudyMaterialRepository studyMaterialRepository) : IRequestHandler<UpdateStudyMaterialCommand, Result<bool>>
{
  public async Task<Result<bool>> Handle(UpdateStudyMaterialCommand request, CancellationToken cancellationToken)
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
    var studyMaterial = await studyMaterialRepository.GetStudyMaterialAsync(classEntity.Id, organization.Id, request.Dto.Id);
    if (studyMaterial == null)
    {
      return Result<bool>.Error("Not Found Study Material");
    }

    studyMaterial.Update(request.Dto.TopicName, request.Dto.MaterialLink, request.Dto.Description);
    await studyMaterialRepository.SaveChangesInStudyMaterialTable();
    return Result<bool>.Ok(true);
  }
}