namespace Qec.Contract.Assessment.DTOs;

public record CreateMcqsWithAiRequest(
   int NumberOfQuestions,
   byte[] FileBuffer,
   string McqComplexityLevel
);