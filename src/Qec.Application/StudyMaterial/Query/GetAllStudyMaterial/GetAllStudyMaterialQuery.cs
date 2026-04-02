using MediatR;
using Qec.Application.Common.Result;
using Qec.Application.StudyMaterial.DTOs;

namespace Qec.Application.StudyMaterial.Query.GetAllStudyMaterial;

public record GetAllStudyMaterialQuery(int OrganizationId, int ClassId) : IRequest<Result<List<StudyMaterialDto>>>;