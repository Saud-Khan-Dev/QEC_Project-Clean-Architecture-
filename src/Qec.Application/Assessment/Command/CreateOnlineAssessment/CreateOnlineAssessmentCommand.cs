using MediatR;
using Qec.Application.Assessment.DTOs;
using Qec.Application.Common.Result;

namespace Qec.Application.Assessment.Command.CreateOnlineAssessment;

public record CreateOnlineAssessmentCommand(CreateOnlineAssessmentDto Dto) : IRequest<Result<bool>>;