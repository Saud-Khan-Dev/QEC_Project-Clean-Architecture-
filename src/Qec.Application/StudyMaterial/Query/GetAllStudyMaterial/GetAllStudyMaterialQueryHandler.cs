using MapsterMapper;
using MediatR;
using Qec.Application.Common.Result;
using Qec.Application.StudyMaterial.DTOs;
using Qec.Domain.Repository.IClassRepository;
using Qec.Domain.Repository.IOrganizationRepository;
using Qec.Domain.Repository.IStudyMaterialRepository;

namespace Qec.Application.StudyMaterial.Query.GetAllStudyMaterial;

public class GetAllStudyMaterialQueryHandler(IOrganizationRepository organizationRepository, IClassRepository classRepository, IStudyMaterialRepository studyMaterialRepository, IMapper mapper) : IRequestHandler<GetAllStudyMaterialQuery, Result<List<StudyMaterialDto>>>
{
  public async Task<Result<List<StudyMaterialDto>>> Handle(GetAllStudyMaterialQuery request, CancellationToken cancellationToken)
  {
    if (request.OrganizationId <= 0 || request.ClassId <= 0)
    {
      return Result<List<StudyMaterialDto>>.Error("Provide the Valid Parameters");
    }

    var organization = await organizationRepository.GetOrganizationById(request.OrganizationId);

    if (organization == null)
    {
      return Result<List<StudyMaterialDto>>.Error("Provide the Valid Parameters");
    }

    var classEntity = await classRepository.GetClassById(organization.Id, request.ClassId);
    if (classEntity == null)
    {
      return Result<List<StudyMaterialDto>>.Error("No Class Found");
    }

    var studyMaterials = await studyMaterialRepository.GetAllStudyMaterialAsync(classEntity.Id, organization.Id);

    if (!studyMaterials.Any())
    {
      return Result<List<StudyMaterialDto>>.Error("Not uploaded yet");
    }

    return Result<List<StudyMaterialDto>>.Ok(mapper.Map<List<StudyMaterialDto>>(studyMaterials));


  }
}