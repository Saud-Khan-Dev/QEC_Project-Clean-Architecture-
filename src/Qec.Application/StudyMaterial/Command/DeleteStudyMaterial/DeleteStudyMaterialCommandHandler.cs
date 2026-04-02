using MediatR;
using Qec.Application.Common.Result;
using Qec.Domain.Repository.IClassRepository;
using Qec.Domain.Repository.IOrganizationRepository;
using Qec.Domain.Repository.IStudyMaterialRepository;

namespace Qec.Application.StudyMaterial.Command.DeleteStudyMaterial;

public class DeleteStudyMaterialCommandHandler(IOrganizationRepository organizationRepository, IClassRepository classRepository, IStudyMaterialRepository studyMaterialRepository) : IRequestHandler<DeleteStudyMaterialCommand, Result<bool>>
{
  public async Task<Result<bool>> Handle(DeleteStudyMaterialCommand request, CancellationToken cancellationToken)
  {
    if (request.OrganizationId <= 0 || request.ClassId <= 0|| request.StudyMaterialId <= 0)
    {
      return Result<bool>.Error("Provide the Valid Parameters");
    }

    var organization = await organizationRepository.GetOrganizationById(request.OrganizationId);

    if (organization == null)
    {
      return Result<bool>.Error("Provide the Valid Parameters");
    }

    var classEntity = await classRepository.GetClassById(organization.Id, request.ClassId);
    if (classEntity == null)
    {
      return Result<bool>.Error("No Class Found");
    }

    var sm = await studyMaterialRepository.RemoveStudyMaterialAsync(classEntity.Id, organization.Id, request.StudyMaterialId);

    if (!sm)
    {
      return Result<bool>.Error("Not Found to delete");
    }

    await studyMaterialRepository.SaveChangesInStudyMaterialTable();
    return Result<bool>.Ok(true);


  }
}