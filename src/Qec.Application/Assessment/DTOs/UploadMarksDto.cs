namespace Qec.Application.Assessment.DTOs;

public record UploadMarksDto(
    int ClassId,
    int AssessmentId,
    IList<StudentMarkDto> StudentMarkDtos
    );

public record StudentMarkDto(
int StudentId,
double ObtainedMarks
);