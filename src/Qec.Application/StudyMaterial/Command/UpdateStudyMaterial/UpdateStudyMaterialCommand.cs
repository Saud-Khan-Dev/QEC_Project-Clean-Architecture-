using MediatR;
using Qec.Application.Common.Result;
using Qec.Application.StudyMaterial.DTOs;

namespace Qec.Application.StudyMaterial.Command.UpdateStudyMaterial;

public record UpdateStudyMaterialCommand(StudyMaterialDto Dto, int OrganizationId) : IRequest<Result<bool>>;