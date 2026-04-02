using MapsterMapper;
using MediatR;
using Qec.Application.Common.Result;
using Qec.Application.StudyMaterial.DTOs;
using Qec.Domain.Repository.IClassRepository;
using Qec.Domain.Repository.IOrganizationRepository;
using Qec.Domain.Repository.IStudyMaterialRepository;

namespace Qec.Application.StudyMaterial.Query.GetStudyMaterial;

public class GetStudyMaterialQueryHandler(IOrganizationRepository organizationRepository, IClassRepository classRepository, IStudyMaterialRepository studyMaterialRepository, IMapper mapper) : IRequestHandler<GetStudyMaterialQuery, Result<StudyMaterialDto>>
{
  public async Task<Result<StudyMaterialDto>> Handle(GetStudyMaterialQuery request, CancellationToken cancellationToken)
  {
    if (request.OrganizationId <= 0 || request.ClassId <= 0 || request.StudyMaterialId <= 0)
    {
      return Result<StudyMaterialDto>.Error("Provide the Valid Parameters");
    }

    var organization = await organizationRepository.GetOrganizationById(request.OrganizationId);

    if (organization == null)
    {
      return Result<StudyMaterialDto>.Error("Provide the Valid Parameters");
    }

    var classEntity = await classRepository.GetClassById(organization.Id, request.ClassId);
    if (classEntity == null)
    {
      return Result<StudyMaterialDto>.Error("No Class Found");
    }

    var sm = await studyMaterialRepository.GetStudyMaterialAsync(classEntity.Id, organization.Id, request.StudyMaterialId);
    if (sm == null)
    {
      return Result<StudyMaterialDto>.Error("No Study Material Found");
    }
    return Result<StudyMaterialDto>.Ok(mapper.Map<StudyMaterialDto>(sm));

  }
}