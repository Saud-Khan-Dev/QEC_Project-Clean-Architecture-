using System.Text.Json;
using MediatR;
using Qec.Application.Assessment.DTOs;
using Qec.Application.Common.Interface.Service.AiService;
using Qec.Application.Common.Interface.Service.FileExtractionService;
using Qec.Application.Common.Result;

namespace Qec.Application.Assessment.Command.GenerateMcqsWithAi;

public class GenerateMcqsWithAiCommandHandler(IFileExtractionService fileExtractionService, IAiService aiService) : IRequestHandler<GenerateMcqsWithAiCommand, Result<List<AiMcqResponseDto>>>
{
  public async Task<Result<List<AiMcqResponseDto>>> Handle(GenerateMcqsWithAiCommand request, CancellationToken cancellationToken)
  {
    using var stream = new MemoryStream(request.Dto.FileBuffer);
    var extractedText = await fileExtractionService.ExtractTextFromFile(stream);
    var mcqsResult = await aiService.GenerateMcqWith(extractedText, request.Dto.NumberOfQuestions, request.Dto.McqComplexityLevel);
    if (!mcqsResult.Any())
    {
      return Result<List<AiMcqResponseDto>>.Error("something went wrong during creating Mcqs");
    }


    return Result<List<AiMcqResponseDto>>.Ok(mcqsResult);
  }
}