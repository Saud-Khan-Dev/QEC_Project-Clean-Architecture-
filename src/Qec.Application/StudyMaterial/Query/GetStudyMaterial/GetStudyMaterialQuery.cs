using MediatR;
using Qec.Application.Common.Result;
using Qec.Application.StudyMaterial.DTOs;

namespace Qec.Application.StudyMaterial.Query.GetStudyMaterial;

public record GetStudyMaterialQuery(int OrganizationId, int ClassId, int StudyMaterialId)
    : IRequest<Result<StudyMaterialDto>>;