using MediatR;
using Qec.Application.Assessment.DTOs;
using Qec.Application.Common.Result;

namespace Qec.Application.Assessment.Command.GenerateMcqsWithAi;

public record GenerateMcqsWithAiCommand(CreateMcqsWithAiDto Dto) : IRequest<Result<List<AiMcqResponseDto>>>;