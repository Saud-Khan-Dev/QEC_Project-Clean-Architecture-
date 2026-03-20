using MediatR;
using Qec.Application.Assessment.DTOs;
using Qec.Application.Common.Result;

namespace Qec.Application.Assessment.Command.McqSubmission;

public record McqSubmissionCommand(McqSubmissionDto Dto) : IRequest<Result<bool>>;