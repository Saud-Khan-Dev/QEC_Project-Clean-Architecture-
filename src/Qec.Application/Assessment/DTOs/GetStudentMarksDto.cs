namespace Qec.Application.Assessment.DTOs;

public record GetStudentMarksDto(
    int Id,
    int StudentId,
    double ObtainedMarks,
    AssessmentResponseDto Assessment
    );

