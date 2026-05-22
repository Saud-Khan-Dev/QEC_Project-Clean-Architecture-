using Qec.Application.Assessment.DTOs;

public record AssignmentResponseDto(
  int Id,
  AssessmentResponseDto Assessment
);