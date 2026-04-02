using MediatR;
using Qec.Application.Common.Result;

namespace Qec.Application.StudyMaterial.Command.DeleteStudyMaterial;

public record DeleteStudyMaterialCommand(int OrganizationId, int ClassId, int StudyMaterialId) : IRequest<Result<bool>>;