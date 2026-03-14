namespace Qec.Application.Assessment.DTOs;

public record GetStudentMarksDto(
    int Id,
    int StudentId,
    int ObtainedMarks,
    AssessmentResponseDto Assessment
    );

