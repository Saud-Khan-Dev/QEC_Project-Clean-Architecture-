using MediatR;
using Qec.Application.Common.Result;
using Qec.Application.StudyMaterial.DTOs;

namespace Qec.Application.StudyMaterial.Command.CreateStudyMaterial;

public record CreateStudyMaterialCommand(CreateStudyMaterialDto Dto, int OrganizationId) : IRequest<Result<bool>>;