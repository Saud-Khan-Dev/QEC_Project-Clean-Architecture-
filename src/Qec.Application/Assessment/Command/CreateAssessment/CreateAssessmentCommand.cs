using MediatR;
using Qec.Application.Assessment.DTOs;
using Qec.Application.Common.Result;

namespace Qec.Application.Assessment.Command.CreateAssessment;

public record CreateAssessmentCommand(CreateAssessmentDto Dto):IRequest<Result<bool>>;