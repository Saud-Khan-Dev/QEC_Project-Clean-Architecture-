using System.Globalization;
using Qec.Application.Assessment.DTOs;

namespace Qec.Application.Common.Interface.Service.AiService;

public interface IAiService
{
    Task<List<AiMcqResponseDto>> GenerateMcqWith(
    string fileContent, int questionNumbers, McqComplexityEnum mcqComplexityEnum);
    Task<int> GetTheSimilarityScoreOfAssignment(string assignmentContent, string relatedQuestionsToAssignment);

}